using System;
using System.IO;
using PdfLibrary;

namespace Models.Helpers;

public static class PdfHelper
{
	public static byte[] GetImage(string pdfPath, int pageIndex, float zoomRatio = 1f)
	{
		using PdfDocument pdfDocument = new PdfDocument(File.ReadAllBytes(pdfPath));
		if (pdfDocument.Pages.Count <= pageIndex)
		{
			throw new Exception($"Tập tin PDF này không có trang {pageIndex + 1}");
		}
		return pdfDocument.Pages[pageIndex].ConvertToImage(zoomRatio);
	}
}
