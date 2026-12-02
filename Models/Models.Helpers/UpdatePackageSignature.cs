using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Models.Helpers;

/// <summary>
/// Xác thực chữ ký số của gói cập nhật (.zip).
/// Gói hợp lệ phải chứa file <see cref="SignatureFileName"/> = chữ ký RSA-SHA256 (base64)
/// trên manifest của TẤT CẢ các file còn lại trong gói (đường dẫn tương đối + SHA-256).
/// Gói được ký bằng script tools\Sign-UpdatePackage.ps1 với private key giữ riêng ngoài source.
/// Thuật toán manifest ở đây phải khớp tuyệt đối với script ký.
/// </summary>
public static class UpdatePackageSignature
{
	public const string SignatureFileName = "signature.maubieu";

	// Public key tương ứng với private key dùng để ký gói. Đổi key => phải build và phát hành lại app.
	private const string PublicKeyXml = "<RSAKeyValue><Modulus>tjF8Zlu7V9nkwM0WO2n5y/XGs4qNJI1GCfqMccZVkclDffVluMH5x1sfbta71LRpKrmpQWXuhm6ueSPpm0eHrbceAdX67i0139/PDs5hgu8tYumnQEPvPL/52JxlPhE/3lQlTh/wJh+4QM9TehzcOJTsOxj43CbqwJQCDo6uXsrTlL91mJ8zToGbH7cWDISGX5nts2C3xOQ8RSD1/qbfhlLkL1euUzetFJmOGUMAQscpnWNg4BSjXxCkNfM3CuBrRT/+bG+lQoHXiyLia5itGsLRxvtkkcDE4Iie3IcAFUVp8Hrk600ByYv2/LkxawJ5fwGwHRez/RaoYU+xrotANFpV+g+lg0kl8d6AyZ+nslDYAXc9eR6D+eidy1htwk89nz29FyOu84wRO/HVGSuxC3DGeJJmPCvY2DSzxFkYaIxVTRgCJz/pm9x8Fc7Urr/waXTFiYwfk5Mutoc7RAwDa8UIvfwbZ2OZeysinwPiDzkccJ536126TcbmpK5b+B01</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";

	private const int PROV_RSA_AES = 24;

	/// <summary>Trả về true nếu thư mục (đã giải nén) mang chữ ký hợp lệ và không có file nào bị thêm/sửa/xóa.</summary>
	public static bool Verify(string packageFolder, out string error)
	{
		error = null;
		string signaturePath = Path.Combine(packageFolder, SignatureFileName);
		if (!File.Exists(signaturePath))
		{
			error = "Gói cập nhật chưa được ký số (thiếu " + SignatureFileName + ")!";
			return false;
		}
		byte[] signature;
		try
		{
			signature = Convert.FromBase64String(File.ReadAllText(signaturePath).Trim());
		}
		catch (FormatException)
		{
			error = "Chữ ký số của gói cập nhật bị lỗi định dạng!";
			return false;
		}
		byte[] manifest = BuildManifest(packageFolder);
		using RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(new CspParameters(PROV_RSA_AES));
		rsa.PersistKeyInCsp = false;
		rsa.FromXmlString(PublicKeyXml);
		using SHA256 sha = new SHA256CryptoServiceProvider();
		bool valid = rsa.VerifyData(manifest, sha, signature);
		if (!valid)
		{
			error = "Chữ ký số của gói cập nhật không hợp lệ hoặc gói đã bị chỉnh sửa!";
		}
		return valid;
	}

	/// <summary>
	/// Manifest: mỗi dòng "duong\dan\tuong\doi(lowercase)|sha256hex(lowercase)", sắp xếp ordinal,
	/// nối bằng '\n', mã hóa UTF-8 (không BOM). Bỏ qua chính file chữ ký.
	/// </summary>
	public static byte[] BuildManifest(string packageFolder)
	{
		string root = Path.GetFullPath(packageFolder).TrimEnd('\\', '/') + "\\";
		List<string> lines = new List<string>();
		using SHA256 sha = new SHA256CryptoServiceProvider();
		foreach (string file in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
		{
			string relative = Path.GetFullPath(file).Substring(root.Length).Replace('/', '\\').ToLowerInvariant();
			if (relative == SignatureFileName)
			{
				continue;
			}
			byte[] hash;
			using (FileStream stream = File.OpenRead(file))
			{
				hash = sha.ComputeHash(stream);
			}
			lines.Add(relative + "|" + BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant());
		}
		lines.Sort(StringComparer.Ordinal);
		return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(string.Join("\n", lines.ToArray()));
	}
}
