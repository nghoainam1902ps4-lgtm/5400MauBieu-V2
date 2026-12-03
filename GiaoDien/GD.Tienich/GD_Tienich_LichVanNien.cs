using Controls.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using Models.ResourceFiles.Core;


namespace GD.Tienich;

public class GD_Tienich_LichVanNien : Form
{
	private enum Can
	{
		Giáp,
		Ất,
		Bính,
		Đinh,
		Mậu,
		Kỷ,
		Canh,
		Tân,
		Nhâm,
		Quý
	}

	private enum Chi
	{
		Tý,
		Sửu,
		Dần,
		Mão,
		Thìn,
		Tỵ,
		Ngọ,
		Mùi,
		Thân,
		Dậu,
		Tuất,
		Hợi
	}

	private List<string> lstdn = new List<string>();

	private List<string> danhngon = new List<string>();

	public DateTime dt;

	private int id = 0;

	private string thangNam;

	private string ngay;

	private string thu;

	private Color cthangNam = Color.Black;

	private Color cNgay = Color.Blue;

	private Color cThu = Color.Tomato;

	private Point pt;

	private Color cNam = Color.Yellow;

	private List<string> lunarevents = new List<string>();

	private Point stday;

	private Point enday;

	private string sukien = "";

	private int[,] arr = new int[6, 7];

	private string[] GioHoangDao = new string[6] { "Tý, Sửu, Mão, Ngọ, Thân, Dậu", "Dần, Mão, Tỵ, Thân, Tuất, Hợi", "Tý, Sửu, Thìn, Tỵ, Mùi, Tuất", "Tý, Dần, Mão, Ngọ, Mùi, Dậu", "Dần, Thìn, Tỵ, Thân, Dậu, Hợi", "Sửu, Thìn, Ngọ, Mùi, Tuất, Hợi" };

	private string[] sukienDL = new string[16]
	{
		"01/01:Tết dương lịch", "03/02:Ngày thành lập Đảng cộng sản Việt Nam", "14/02:Ngày lễ tình yêu", "27/02:Ngày thầy thuốc Việt Nam", "08/03:Ngày Quốc tế Phụ nữ", "26/03:Ngày thành lập Đoàn TNCS Hồ Chí Minh", "30/04:Ngày giải phóng Miền Nam, thống nhất tổ quốc", "01/05:Ngày quốc tế lao động", "19/05:Ngày sinh Chủ tịch Hồ Chí Minh", "01/06:Ngày quốc tế thiếu nhi",
		"21/06:Ngày báo chí Việt Nam", "19/08:Ngày cách mạng tháng 8 thành công", "02/09:Ngày quốc khánh nước CHXH Chủ nghĩa Việt Nam", "20/10:Ngày thành lập Hội liên hiệp phụ nữ Việt Nam", "20/11:Ngày nhà giáo Việt Nam", "22/12:Ngày thành lập quân đội nhân dân Việt Nam"
	};

	private string[] sukienAL = new string[12]
	{
		"01/01:Tết nguyên đán", "15/01:Tết nguyên tiêu", "03/03:Tết hàn thực", "10/03:Giỗ tổ Hùng Vương", "14/04:Tết dân tộc Khmer", "15/04:Lễ phật đản", "15/05:Tết Đoan Ngọ", "15/07:Lễ Vu Lan", "15/08:Tết Trung Thu", "9/9:Tết Trùng Cửu",
		"10/10:Tết Trùng Thập", "23/12:Tết Ông Công Ông Táo"
	};

	private string[] danhngonQ = new string[15]
	{
		"Sống chỉ vì mình là một sự lạm dụng (W.Shakespeare)", "Cuộc sống những người tốt là tuổi thanh xuân vĩnh viễn (S.Nô-đi-ê)", "Nếu ai hy sinh để duy trì cuộc sống cho con người thì tức là, người đó đã sống đúng và chết không vô ích (V.Nê-đơ-van)", "Thước đo cuộc đời không phải ở chỗ nó dài hay nó ngắn, mà ở chỗ bạn đã sử dụng nó như thế nào (M.Mông-te-nhơ)", "Sứ mệnh chân chính của con người là sống, chứ không phải tồn tại (G.Lơn-đơn)", "Không ít người dùng nửa đầu tiên của cuộc đời để làm nửa thứ hai trở nên thảm hại và thấp hèn (La Bruy-e)", "Muốn thực hiện được những việc lớn, thì phải sống như là không bao giờ chết được (L. Vô-vơ-nác)", "Bước vào cuộc đời là bước vào cuộc chiến đấu (F.Vôn-te)", "Cuộc đời dù thế nào chăng nữa vẫn tốt đẹp hơn giấc mơ, chẳng khác gì sức khỏe tốt hơn bệnh tật (I.Tuốc-ghê-nép)", "Trẻ trung mãi lên cùng năm tháng – Đó là nghệ thuật sống chân chính! (E.Ten-lơ-man)",
		"Ý nghĩa cuộc đời một con người là ở chỗ phải trở thành nguồn nhiệt lượng và ánh sáng cho người khác (S.Rô-bin-xơn)", "Khát vọng vươn lên phía trước, đó chính là mục đích cuộc sống (M. Gooc-ki)", "Ta chỉ được sống có một lần, song bù lại cho đến chót (G.Man-kin)", "Cuộc đời này không quá chật hẹp, nếu bạn biết đúng chỗ của mình (Rô-ma-Khay-am)", "Thiên nhiên ban cho ta cuộc sống không lâu dài, nhưng ký ức về một cuộc đời sống đẹp thì còn lại mãi mãi (M.Xi-xê-rô)"
	};

	public List<string> events = new List<string>();

	private IContainer components = null;

	public PictureBox pictureBox1;

	private PictureBox pic_CLose;

	private PictureBox pic_Minimize;

	private Panel panel1;

	private PictureBox Previous;

	private PictureBox Next;

	private ToolTip toolTip1;

	private Timer timer1;

	private PictureBox NgayHienTai;

	private PictureBox LichThang;

	public PictureBox pictureBox2;

	public GD_Tienich_LichVanNien()
	{
		InitializeComponent();
	}

	// Hỗ trợ màn hình phóng to (125%...): phần lịch được vẽ tay bằng toạ độ thiết kế ở 96 DPI.
	// Trong hàm vẽ: ScaleTransform(DpiF), kích thước khung dùng LW/LH (đổi về 96 DPI), font dùng PxFont
	// (đơn vị pixel ở 96 DPI) để chữ chỉ được phóng một lần bởi ScaleTransform. Ở 100% DpiF = 1: như cũ.
	private static float DpiF => global::Controls.Helpers.DpiHelper.Factor;

	private static int LW(Control c) => (int)Math.Round(c.Width / DpiF);

	private static int LH(Control c) => (int)Math.Round(c.Height / DpiF);

	private static Font PxFont(string name, float sizeInPoints, FontStyle style = FontStyle.Regular)
	{
		return new Font(name, sizeInPoints * 96f / 72f, style, GraphicsUnit.Pixel);
	}

	private void LichVanNien_Load(object sender, EventArgs e)
	{
		dt = DateTime.Today;
		thangNam = "THÁNG " + dt.Month;
		ngay = dt.Day.ToString();
		thu = GetThu(dt);
		id = GetThufromNgay(dt);
		danhngon = WrapText(danhngonQ[id], pictureBox1.Width - 40, new Font(Font.Name, 10f, FontStyle.Italic));
		string[] array = sukienDL;
		foreach (string text in array)
		{
			if (text.Trim().Split(':')[0].Trim() == dt.Day.ToString("00") + "/" + dt.Month.ToString("00"))
			{
				sukien = text.Trim().Split(':')[1].Trim();
				break;
			}
		}
		string[] array2 = sukienAL;
		foreach (string text2 in array2)
		{
			if (text2.Trim().Split(':')[0].Trim() == Solar2Lunar(dt.Day, dt.Month, dt.Year).ToString().Substring(0, 5))
			{
				if (sukien == "")
				{
					sukien = text2.Trim().Split(':')[1].Trim();
				}
				else
				{
					sukien = sukien + Environment.NewLine + text2.Trim().Split(':')[1].Trim();
				}
				break;
			}
		}
		timer1.Start();
		pictureBox1.Visible = true;
		pictureBox2.Visible = false;
	}

	public string GetThu(DateTime dt)
	{
		return new DateTime(dt.Year, dt.Month, dt.Day).DayOfWeek switch
		{
			DayOfWeek.Monday => "THỨ HAI", 
			DayOfWeek.Tuesday => "THỨ HAI", 
			DayOfWeek.Wednesday => "THỨ TƯ", 
			DayOfWeek.Thursday => "THỨ NĂM", 
			DayOfWeek.Friday => "THỨ SÁU", 
			DayOfWeek.Saturday => "THỨ BẢY", 
			DayOfWeek.Sunday => "CHỦ NHẬT", 
			_ => "", 
		};
	}

	public string CanChiNam(int yy)
	{
		return string.Concat((Can)((yy + 6) % 10), " ", (Chi)((yy + 8) % 12));
	}

	public string CanChiThang(int mm, int yy)
	{
		return string.Concat((Can)((yy * 12 + mm + 3) % 10), " ", (Chi)((mm + 1) % 12));
	}

	public string CanChiNgay(int dd, int mm, int yy)
	{
		return string.Concat((Can)(INT(SolarToJD(dd, mm, yy) + 9.5) % 10), " ", (Chi)(INT(SolarToJD(dd, mm, yy) + 1.5) % 12));
	}

	public int INT(double d)
	{
		return (int)Math.Floor(d);
	}

	public int MOD(int x, int y)
	{
		int num = x - (int)((double)y * Math.Floor((double)x / (double)y));
		if (num == 0)
		{
			num = y;
		}
		return num;
	}

	public double SolarToJD(int D, int M, int Y)
	{
		if (Y > 1582 || (Y == 1582 && M > 10) || (Y == 1582 && M == 10 && D > 14))
		{
			return (double)(367 * Y - INT(7 * (Y + INT((M + 9) / 12)) / 4) - INT(3 * (INT((Y + (M - 9) / 7) / 100) + 1) / 4) + INT(275 * M / 9) + D) + 1721028.5;
		}
		return (double)(367 * Y - INT(7 * (Y + 5001 + INT((M - 9) / 7)) / 4) + INT(275 * M / 9) + D) + 1729776.5;
	}

	public int[] SolarFromJD(double JD)
	{
		int num = INT(JD + 0.5);
		double num2 = JD + 0.5 - (double)num;
		int num3;
		if (num < 2299161)
		{
			num3 = num;
		}
		else
		{
			int num4 = INT(((double)num - 1867216.25) / 36524.25);
			num3 = num + 1 + num4 - INT(num4 / 4);
		}
		int num5 = num3 + 1524;
		int num6 = INT(((double)num5 - 122.1) / 365.25);
		int num7 = INT(365.25 * (double)num6);
		int num8 = INT((double)(num5 - num7) / 30.6001);
		int num9 = INT((double)(num5 - num7 - INT(30.6001 * (double)num8)) + num2);
		int num10 = ((num8 >= 14) ? (num8 - 13) : (num8 - 1));
		int num11 = ((num10 >= 3) ? (num6 - 4716) : (num6 - 4715));
		return new int[3] { num9, num10, num11 };
	}

	public int[] LocalFromJD(double JD)
	{
		return SolarFromJD(JD + 7.0 / 24.0);
	}

	public double LocalToJD(int D, int M, int Y)
	{
		return SolarToJD(D, M, Y) - 7.0 / 24.0;
	}

	public double NewMoon(int k)
	{
		double num = (double)k / 1236.85;
		double num2 = num * num;
		double num3 = num2 * num;
		double num4 = Math.PI / 180.0;
		double num5 = 2415020.75933 + 29.53058868 * (double)k + 0.0001178 * num2 - 1.55E-07 * num3;
		num5 += 0.00033 * Math.Sin((166.56 + 132.87 * num - 0.009173 * num2) * num4);
		double num6 = 359.2242 + 29.10535608 * (double)k - 3.33E-05 * num2 - 3.47E-06 * num3;
		double num7 = 306.0253 + 385.81691806 * (double)k + 0.0107306 * num2 + 1.236E-05 * num3;
		double num8 = 21.2964 + 390.67050646 * (double)k - 0.0016528 * num2 - 2.39E-06 * num3;
		double num9 = (0.1734 - 0.000393 * num) * Math.Sin(num6 * num4) + 0.0021 * Math.Sin(2.0 * num4 * num6);
		num9 = num9 - 0.4068 * Math.Sin(num7 * num4) + 0.0161 * Math.Sin(num4 * 2.0 * num7);
		num9 -= 0.0004 * Math.Sin(num4 * 3.0 * num7);
		num9 = num9 + 0.0104 * Math.Sin(num4 * 2.0 * num8) - 0.0051 * Math.Sin(num4 * (num6 + num7));
		num9 = num9 - 0.0074 * Math.Sin(num4 * (num6 - num7)) + 0.0004 * Math.Sin(num4 * (2.0 * num8 + num6));
		num9 = num9 - 0.0004 * Math.Sin(num4 * (2.0 * num8 - num6)) - 0.0006 * Math.Sin(num4 * (2.0 * num8 + num7));
		num9 = num9 + 0.001 * Math.Sin(num4 * (2.0 * num8 - num7)) + 0.0005 * Math.Sin(num4 * (2.0 * num7 + num6));
		double num10 = ((!(num < -11.0)) ? (-0.000278 + 0.000265 * num + 0.000262 * num2) : (0.001 + 0.000839 * num + 0.0002261 * num2 - 8.45E-06 * num3 - 8.1E-08 * num * num3));
		return num5 + num9 - num10;
	}

	public double SunLongitude(double jdn)
	{
		double num = (jdn - 2451545.0) / 36525.0;
		double num2 = num * num;
		double num3 = Math.PI / 180.0;
		double num4 = 357.5291 + 35999.0503 * num - 0.0001559 * num2 - 4.8E-07 * num * num2;
		double num5 = 280.46645 + 36000.76983 * num + 0.0003032 * num2;
		double num6 = (1.9146 - 0.004817 * num - 1.4E-05 * num2) * Math.Sin(num3 * num4);
		num6 = num6 + (0.019993 - 0.000101 * num) * Math.Sin(num3 * 2.0 * num4) + 0.00029 * Math.Sin(num3 * 3.0 * num4);
		double num7 = num5 + num6;
		num7 *= num3;
		return num7 - Math.PI * 2.0 * (double)INT(num7 / (Math.PI * 2.0));
	}

	public int[] LunarMonth11(int Y)
	{
		double num = LocalToJD(31, 12, Y) - 2415021.076998695;
		int num2 = INT(num / 29.530588853);
		double jD = NewMoon(num2);
		int[] array = LocalFromJD(jD);
		double num3 = SunLongitude(LocalToJD(array[0], array[1], array[2]));
		if (num3 > 4.71238898038469)
		{
			jD = NewMoon(num2 - 1);
		}
		return LocalFromJD(jD);
	}

	public int[][] LunarYear(int Y)
	{
		int[][] array = null;
		int[] array2 = LunarMonth11(Y - 1);
		double num = LocalToJD(array2[0], array2[1], array2[2]);
		int num2 = (int)Math.Floor(0.5 + (num - 2415021.076998695) / 29.530588853);
		int[] array3 = LunarMonth11(Y);
		double num3 = LocalToJD(array3[0], array3[1], array3[2]) - num;
		bool flag = num3 > 365.0;
		array = (flag ? new int[14][] : new int[13][]);
		array[0] = new int[5]
		{
			array2[0],
			array2[1],
			array2[2],
			0,
			0
		};
		array[array.Length - 1] = new int[5]
		{
			array3[0],
			array3[1],
			array3[2],
			0,
			0
		};
		for (int i = 1; i < array.Length - 1; i++)
		{
			double jD = NewMoon(num2 + i);
			int[] array4 = LocalFromJD(jD);
			array[i] = new int[5]
			{
				array4[0],
				array4[1],
				array4[2],
				0,
				0
			};
		}
		for (int j = 0; j < array.Length; j++)
		{
			array[j][3] = MOD(j + 11, 12);
		}
		if (flag)
		{
			initLeapYear(array);
		}
		return array;
	}

	public void initLeapYear(int[][] ret)
	{
		double[] array = new double[ret.Length];
		for (int i = 0; i < ret.Length; i++)
		{
			int[] array2 = ret[i];
			double jdn = LocalToJD(array2[0], array2[1], array2[2]);
			array[i] = SunLongitude(jdn);
		}
		bool flag = false;
		for (int j = 0; j < ret.Length; j++)
		{
			if (flag)
			{
				ret[j][3] = MOD(j + 10, 12);
				continue;
			}
			double num = array[j];
			double num2 = array[j + 1];
			if (Math.Floor(num / Math.PI * 6.0) == Math.Floor(num2 / Math.PI * 6.0))
			{
				flag = true;
				ret[j][4] = 1;
				ret[j][3] = MOD(j + 10, 12);
			}
		}
	}

	public string Solar2Lunar(int D, int M, int Y)
	{
		int num = Y;
		int[][] array = LunarYear(Y);
		int[] array2 = array[array.Length - 1];
		double num2 = LocalToJD(D, M, Y);
		double num3 = LocalToJD(array2[0], array2[1], array2[2]);
		if (num2 >= num3)
		{
			array = LunarYear(Y + 1);
			num = Y + 1;
		}
		int i;
		for (i = array.Length - 1; num2 < LocalToJD(array[i][0], array[i][1], array[i][2]); i--)
		{
		}
		int num4 = (int)(num2 - LocalToJD(array[i][0], array[i][1], array[i][2])) + 1;
		int num5 = array[i][3];
		if (num5 >= 11)
		{
			num--;
		}
		string text = num4.ToString("00");
		string text2 = num5.ToString("00");
		return text + "/" + text2 + "/" + num + "/" + array[i][4];
	}

	private void pic_CLose_Click(object sender, EventArgs e)
	{
		timer1.Stop();
		Close();
	}

	private void pic_CLose_MouseMove(object sender, MouseEventArgs e)
	{
		//pic_CLose.Image = Resources.close_flat_move; //(System.Drawing.Image)resources.GetObject("LichThang.BackgroundImage");
		pic_CLose.Image = Icons.close_flat_move;

    }

	private void pic_CLose_MouseLeave(object sender, EventArgs e)
	{
		pic_CLose.Image = Icons.close_flat_move;    //Resources.close_f;
	}

	private void pic_Minimize_Click(object sender, EventArgs e)
	{
		base.WindowState = FormWindowState.Minimized;
	}

	private void pic_Minimize_MouseMove(object sender, MouseEventArgs e)
	{
		pic_Minimize.Image =  Icons.minimize_flat_red;//Resources.minimize_flat_red;
	}

	private void pic_Minimize_MouseLeave(object sender, EventArgs e)
	{
		pic_Minimize.Image = Icons.Minimize1; //Resources.Minimize1;
	}

	private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			pt = new Point(Control.MousePosition.X - base.Location.X, Control.MousePosition.Y - base.Location.Y);
		}
	}

	private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			if (Control.MousePosition.Y - pt.Y >= 0)
			{
				base.Location = new Point(Control.MousePosition.X - pt.X, Control.MousePosition.Y - pt.Y);
			}
			else
			{
				base.Location = new Point(Control.MousePosition.X - pt.X, 0);
			}
		}
	}

	public SizeF GetSizeOfText(Graphics g, string text, Font font)
	{
		return g.MeasureString(text, font);
	}

	private void pictureBox1_Paint(object sender, PaintEventArgs e)
	{
		e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
		e.Graphics.ScaleTransform(DpiF, DpiF); // vẽ theo toạ độ thiết kế 96 DPI, phóng theo DPI màn hình
		e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(150, Color.White)), new Rectangle(0, 0, LW(pictureBox1), LH(pictureBox1)));
		e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(250, 247, 202)), new Rectangle(0, 356, LW(pictureBox1) - 1, LH(pictureBox1) - 356));
		e.Graphics.DrawString(dt.Year.ToString(), PxFont(Font.Name, 18f, FontStyle.Bold), new SolidBrush(Color.Brown), new PointF(((float)LW(pictureBox1) - GetSizeOfText(e.Graphics, dt.Year.ToString(), PxFont(Font.Name, 18f, FontStyle.Bold)).Width) / 2f, 20f));
		e.Graphics.DrawRectangle(Pens.DarkGray, new Rectangle(0, 0, LW(pictureBox1) - 1, LH(pictureBox1) - 1));
		e.Graphics.DrawString(thangNam, PxFont(Font.Name, 14f, FontStyle.Bold), new SolidBrush(cthangNam), new PointF(((float)LW(pictureBox1) - GetSizeOfText(e.Graphics, thangNam, PxFont(Font.Name, 14f, FontStyle.Bold)).Width) / 2f, 50f));
		e.Graphics.DrawString(ngay, PxFont("Arial", 100f, FontStyle.Bold), new SolidBrush(cNgay), new PointF(((float)LW(pictureBox1) - GetSizeOfText(e.Graphics, ngay, PxFont("Arial", 100f)).Width) / 2f, 100f));
		e.Graphics.DrawString(thu, PxFont("Arial", 18f, FontStyle.Bold), new SolidBrush(cThu), new PointF(((float)LW(pictureBox1) - GetSizeOfText(e.Graphics, thu, PxFont("Arial", 18f, FontStyle.Bold)).Width) / 2f, 266f));
		sukien = sukien.Trim();
		if (sukien == "")
		{
			for (int i = 0; i <= danhngon.Count - 1; i++)
			{
				e.Graphics.DrawString(danhngon[i], PxFont(Font.Name, 10f, FontStyle.Italic), new SolidBrush(Color.Blue), new PointF(((float)LW(pictureBox1) - GetSizeOfText(e.Graphics, danhngon[i], PxFont(Font.Name, 10f, FontStyle.Italic)).Width) / 2f, 316f + (float)i * GetSizeOfText(e.Graphics, danhngon[i], PxFont(Font.Name, 10f, FontStyle.Italic)).Height));
			}
		}
		else
		{
			for (int j = 0; j <= WrapText(sukien, LW(pictureBox1) - 56, PxFont(Font.Name, 10f, FontStyle.Italic)).Count - 1; j++)
			{
				e.Graphics.DrawString(WrapText(sukien, LW(pictureBox1) - 56, PxFont(Font.Name, 10f, FontStyle.Italic))[j], PxFont(Font.Name, 10f, FontStyle.Italic), new SolidBrush(Color.Blue), new PointF(((float)LW(pictureBox1) - GetSizeOfText(e.Graphics, WrapText(sukien, LW(pictureBox1) - 56, PxFont(Font.Name, 10f, FontStyle.Italic))[j], PxFont(Font.Name, 10f, FontStyle.Italic)).Width) / 2f, 316f + (float)j * GetSizeOfText(e.Graphics, WrapText(sukien, LW(pictureBox1) - 56, PxFont(Font.Name, 10f, FontStyle.Italic))[j], PxFont(Font.Name, 10f, FontStyle.Italic)).Height));
			}
		}
		e.Graphics.DrawLine(Pens.DarkGray, new Point(0, 356), new Point(LW(pictureBox1), 356));
		e.Graphics.DrawLine(Pens.DarkGray, new Point(140, 356), new Point(140, LH(pictureBox1)));
		e.Graphics.DrawLine(Pens.DarkGray, new Point(LW(pictureBox1) - 140, 356), new Point(LW(pictureBox1) - 140, LH(pictureBox1)));
		e.Graphics.DrawString(Solar2Lunar(dt.Day, dt.Month, dt.Year).ToString().Substring(0, 2), PxFont("Arial", 40f, FontStyle.Bold), new SolidBrush(Color.Black), new PointF(((float)LW(pictureBox1) - GetSizeOfText(e.Graphics, Solar2Lunar(dt.Day, dt.Month, dt.Year).ToString().Substring(0, 2), PxFont("Arial", 40f, FontStyle.Bold)).Width) / 2f, 380f));
		List<string> list = WrapText(GetThanginString(int.Parse(Solar2Lunar(dt.Day, dt.Month, dt.Year).ToString().Trim().Split('/')[1].Trim())), LW(pictureBox1) - 300, PxFont("Arial", 12f, FontStyle.Bold));
		for (int k = 0; k <= list.Count - 1; k++)
		{
			e.Graphics.DrawString(list[k], PxFont("Arial", 12f, FontStyle.Bold), new SolidBrush(Color.Black), new PointF(140f + ((float)(LW(pictureBox1) - 280) - GetSizeOfText(e.Graphics, list[k], PxFont("Arial", 12f, FontStyle.Bold)).Width) / 2f, 440f + (float)k * GetSizeOfText(e.Graphics, list[k], PxFont("Arial", 12f, FontStyle.Bold)).Height));
		}
		e.Graphics.DrawString(CanChiNam(dt.Year).ToUpper(), PxFont("Arial", 16f, FontStyle.Bold), new SolidBrush(Color.Brown), new PointF(140f + ((float)(LW(pictureBox1) - 280) - GetSizeOfText(e.Graphics, CanChiNam(dt.Year).ToUpper(), PxFont("Arial", 16f, FontStyle.Bold)).Width) / 2f, 440f + GetSizeOfText(e.Graphics, CanChiNam(dt.Year).ToUpper(), PxFont("Arial", 16f, FontStyle.Bold)).Height));
		e.Graphics.DrawString("Tháng " + CanChiThang(int.Parse(Solar2Lunar(dt.Day, dt.Month, dt.Year).ToString().Substring(3, 2)), int.Parse(Solar2Lunar(dt.Day, dt.Month, dt.Year).ToString().Substring(6, 4))), PxFont(Font.Name, 10f, FontStyle.Regular), new SolidBrush(Color.Black), new PointF(140f - GetSizeOfText(e.Graphics, "Tháng " + CanChiThang(int.Parse(Solar2Lunar(dt.Day, dt.Month, dt.Year).ToString().Substring(3, 2)), int.Parse(Solar2Lunar(dt.Day, dt.Month, dt.Year).ToString().Substring(6, 4))), PxFont(Font.Name, 10f, FontStyle.Regular)).Width, 363f));
		e.Graphics.DrawString("Ngày " + CanChiNgay(dt.Day, dt.Month, dt.Year), PxFont(Font.Name, 10f, FontStyle.Regular), new SolidBrush(Color.Black), new PointF(140f - GetSizeOfText(e.Graphics, "Ngày " + CanChiNgay(dt.Day, dt.Month, dt.Year), PxFont(Font.Name, 10f, FontStyle.Regular)).Width, 391f));
		e.Graphics.DrawString(DateTime.Now.TimeOfDay.ToString().Split('.')[0].Trim(), PxFont(Font.Name, 10f, FontStyle.Regular), new SolidBrush(Color.Black), new PointF(140f - GetSizeOfText(e.Graphics, DateTime.Now.TimeOfDay.ToString().Split('.')[0].Trim(), PxFont(Font.Name, 10f, FontStyle.Regular)).Width, 419f));
		if (CheckDay(int.Parse(Solar2Lunar(dt.Day, dt.Month, dt.Year).ToString().Substring(3, 2)), CanChiNgay(dt.Day, dt.Month, dt.Year).Split(' ')[1].Trim()) == "Hoàng Đạo")
		{
			e.Graphics.DrawString("Ngày Hoàng Đạo", PxFont(Font.Name, 10f, FontStyle.Regular), new SolidBrush(Color.Black), new PointF(LW(pictureBox1) - 140 + 3, 363f));
			e.Graphics.DrawImage(Icons.star_16, new Point(LW(pictureBox1) - 140 + Convert.ToInt32(GetSizeOfText(e.Graphics, "Ngày Hoàng Đạo", PxFont(Font.Name, 10f, FontStyle.Regular)).Width), 360));
			for (int l = 0; l <= WrapText("Giờ Hoàng Đạo: " + GetGioHD(dt), 120, PxFont(Font.Name, 10f, FontStyle.Regular)).Count - 1; l++)
			{
				e.Graphics.DrawString(WrapText("Giờ Hoàng Đạo: " + GetGioHD(dt), 120, PxFont(Font.Name, 10f, FontStyle.Regular))[l], PxFont(Font.Name, 10f, FontStyle.Regular), new SolidBrush(Color.Black), new PointF(LW(pictureBox1) - 140 + 3, 419f + (float)l * (5f + GetSizeOfText(e.Graphics, WrapText("Giờ Hoàng Đạo: " + GetGioHD(dt), 120, PxFont(Font.Name, 10f, FontStyle.Regular))[l], PxFont(Font.Name, 10f, FontStyle.Regular)).Height)));
			}
		}
		else if (CheckDay(int.Parse(Solar2Lunar(dt.Day, dt.Month, dt.Year).ToString().Substring(3, 2)), CanChiNgay(dt.Day, dt.Month, dt.Year).Split(' ')[1].Trim()) == "Hắc Đạo")
		{
			e.Graphics.DrawString("Ngày Hắc Đạo", PxFont(Font.Name, 10f, FontStyle.Regular), new SolidBrush(Color.Black), new PointF(LW(pictureBox1) - 140 + 3, 363f));
			e.Graphics.DrawImage(Icons.star_16_black, new Point(LW(pictureBox1) - 140 + Convert.ToInt32(GetSizeOfText(e.Graphics, "Ngày Hoàng Đạo", PxFont(Font.Name, 10f, FontStyle.Regular)).Width), 360));
			for (int m = 0; m <= WrapText("Giờ Hoàng Đạo: " + GetGioHD(dt), 120, PxFont(Font.Name, 10f, FontStyle.Regular)).Count - 1; m++)
			{
				e.Graphics.DrawString(WrapText("Giờ Hoàng Đạo: " + GetGioHD(dt), 120, PxFont(Font.Name, 10f, FontStyle.Regular))[m], PxFont(Font.Name, 10f, FontStyle.Regular), new SolidBrush(Color.Black), new PointF(LW(pictureBox1) - 140 + 3, 391f + (float)m * (5f + GetSizeOfText(e.Graphics, WrapText("Giờ Hoàng Đạo: " + GetGioHD(dt), 120, PxFont(Font.Name, 10f, FontStyle.Regular))[m], PxFont(Font.Name, 10f, FontStyle.Regular)).Height)));
			}
		}
		else
		{
			for (int n = 0; n <= WrapText("Giờ Hoàng Đạo: " + GetGioHD(dt), 120, PxFont(Font.Name, 10f, FontStyle.Regular)).Count - 1; n++)
			{
				e.Graphics.DrawString(WrapText("Giờ Hoàng Đạo: " + GetGioHD(dt), 120, PxFont(Font.Name, 10f, FontStyle.Regular))[n], PxFont(Font.Name, 10f, FontStyle.Regular), new SolidBrush(Color.Black), new PointF(LW(pictureBox1) - 140 + 3, 391f + (float)n * (5f + GetSizeOfText(e.Graphics, WrapText("Giờ Hoàng Đạo: " + GetGioHD(dt), 120, PxFont(Font.Name, 10f, FontStyle.Regular))[n], PxFont(Font.Name, 10f, FontStyle.Regular)).Height)));
			}
		}
	}

	public string GetThanginString(int thang)
	{
		return thang switch
		{
			1 => "THÁNG GIÊNG", 
			2 => "THÁNG HAI", 
			3 => "THÁNG BA", 
			4 => "THÁNG TƯ", 
			5 => "THÁNG NĂM", 
			6 => "THÁNG SÁU", 
			7 => "THÁNG BẢY", 
			8 => "THÁNG TÁM", 
			9 => "THÁNG CHÍN", 
			10 => "THÁNG MƯỜI", 
			11 => "THÁNG MƯỜI MỘT", 
			12 => "THÁNG CHẠP", 
			_ => "", 
		};
	}

	private List<string> WrapText(string text, int maxWidthInPixels, Font font)
	{
		string[] array = text.Split(new string[1] { " " }, StringSplitOptions.None);
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		float num = 0f;
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			using Graphics graphics = CreateGraphics();
			SizeF sizeF = graphics.MeasureString(text2, font);
			stringBuilder.Append(text2 + " ");
			num += sizeF.Width;
			if (num > (float)maxWidthInPixels)
			{
				list.Add(stringBuilder.ToString());
				stringBuilder.Clear();
				num = 0f;
			}
		}
		if (stringBuilder.Length > 0)
		{
			list.Add(stringBuilder.ToString());
		}
		return list;
	}

	private void timer1_Tick(object sender, EventArgs e)
	{
		pictureBox1.Invalidate();
	}

	public double DateTojd(double dd, double mm, int yy)
	{
		double num = INT((14.0 - mm) / 12.0);
		double num2 = (double)(yy + 4800) - num;
		double num3 = mm + 12.0 * num - 3.0;
		double num4 = dd + (double)INT((153.0 * num3 + 2.0) / 5.0) + 365.0 * num2 + (double)INT(num2 / 4.0) - (double)INT(num2 / 100.0) + (double)INT(num2 / 400.0) - 32045.0;
		if (num4 < 2299161.0)
		{
			num4 = dd + (double)INT((153.0 * num3 + 2.0) / 5.0) + 365.0 * num2 + (double)INT(num2 / 4.0) - 32083.0;
		}
		return num4;
	}

	private string GetGioHD(DateTime dt)
	{
		double value = DateTojd(dt.Day, dt.Month, dt.Year);
		return GioHoangDao[(Convert.ToInt32(value) + 1) % 6];
	}

	private string CheckDay(int thang, string ngay)
	{
		if (thang == 1 || thang == 7)
		{
			switch (ngay)
			{
			default:
				if (!(ngay == "Mùi"))
				{
					switch (ngay)
					{
					default:
						if (!(ngay == "Dậu"))
						{
							return "";
						}
						goto case "Ngọ";
					case "Ngọ":
					case "Mão":
					case "Hợi":
						return "Hắc Đạo";
					}
				}
				goto case "Tý";
			case "Tý":
			case "Sửu":
			case "Tỵ":
				return "Hoàng Đạo";
			}
		}
		if (thang == 2 || thang == 8)
		{
			switch (ngay)
			{
			default:
				if (!(ngay == "Dậu"))
				{
					switch (ngay)
					{
					default:
						if (!(ngay == "Sửu"))
						{
							return "";
						}
						goto case "Thân";
					case "Thân":
					case "Tỵ":
					case "Hợi":
						return "Hắc Đạo";
					}
				}
				goto case "Dần";
			case "Dần":
			case "Mão":
			case "Mùi":
				return "Hoàng Đạo";
			}
		}
		if (thang == 3 || thang == 9)
		{
			switch (ngay)
			{
			default:
				if (!(ngay == "Hợi"))
				{
					switch (ngay)
					{
					default:
						if (!(ngay == "Sửu"))
						{
							return "";
						}
						goto case "Tuất";
					case "Tuất":
					case "Mùi":
					case "Mão":
						return "Hắc Đạo";
					}
				}
				goto case "Thìn";
			case "Thìn":
			case "Tỵ":
			case "Dậu":
				return "Hoàng Đạo";
			}
		}
		if (thang == 4 || thang == 10)
		{
			switch (ngay)
			{
			default:
				if (!(ngay == "Hợi"))
				{
					switch (ngay)
					{
					default:
						if (!(ngay == "Tỵ"))
						{
							return "";
						}
						goto case "Tý";
					case "Tý":
					case "Dậu":
					case "Mão":
						return "Hắc Đạo";
					}
				}
				goto case "Ngọ";
			case "Ngọ":
			case "Mùi":
			case "Hợi":
				return "Hoàng Đạo";
			}
		}
		if (thang == 5 || thang == 11)
		{
			switch (ngay)
			{
			default:
				if (!(ngay == "Mão"))
				{
					switch (ngay)
					{
					default:
						if (!(ngay == "Tỵ"))
						{
							return "";
						}
						goto case "Dần";
					case "Dần":
					case "Hợi":
					case "Mùi":
						return "Hắc Đạo";
					}
				}
				goto case "Thân";
			case "Thân":
			case "Dậu":
			case "Sửu":
				return "Hoàng Đạo";
			}
		}
		if (thang == 6 || thang == 12)
		{
			switch (ngay)
			{
			default:
				if (!(ngay == "Tỵ"))
				{
					switch (ngay)
					{
					default:
						if (!(ngay == "Dậu"))
						{
							return "";
						}
						goto case "Thìn";
					case "Thìn":
					case "Sửu":
					case "Mùi":
						return "Hắc Đạo";
					}
				}
				goto case "Tuất";
			case "Tuất":
			case "Hợi":
			case "Mão":
				return "Hoàng Đạo";
			}
		}
		return "";
	}

	private void LichBan_Paint(object sender, PaintEventArgs e)
	{
		try
		{
			FillData();
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			e.Graphics.ScaleTransform(DpiF, DpiF); // vẽ theo toạ độ thiết kế 96 DPI, phóng theo DPI màn hình
			e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(150, Color.White)), new Rectangle(0, 0, LW(pictureBox2), LH(pictureBox2)));
			e.Graphics.DrawRectangle(Pens.DarkGray, new Rectangle(0, 0, LW(pictureBox2) - 1, LH(pictureBox2) - 1));
			e.Graphics.DrawString("LỊCH THÁNG " + dt.Month + "/" + dt.Year, PxFont("Arial", 18f, FontStyle.Bold), Brushes.Black, new PointF(((float)LW(pictureBox2) - GetSizeOfText(e.Graphics, "LỊCH THÁNG " + dt.Month + "/" + dt.Year, PxFont("Arial", 18f, FontStyle.Bold)).Width) / 2f, 30f));
			int num = (LW(pictureBox2) - 10) / 7;
			int num2 = (LW(pictureBox2) - 7 * num) / 2;
			for (int i = 0; i <= 7; i++)
			{
				e.Graphics.DrawLine(Pens.Black, new Point(num2 + i * num, 70), new Point(num2 + i * num, 100 + num * 6));
			}
			e.Graphics.DrawLine(Pens.Black, new Point(num2, 70), new Point(num2 + 7 * num, 70));
			for (int j = 0; j <= 6; j++)
			{
				e.Graphics.DrawLine(Pens.Black, new Point(num2, 100 + j * num), new Point(num2 + 7 * num, 100 + j * num));
			}
			for (int k = 0; k <= 6; k++)
			{
				string text = "";
				text = ((k < 0 || k > 5) ? "CN" : ("T" + (k + 2)));
				e.Graphics.DrawString(text, PxFont("Arial", 12f, FontStyle.Bold), Brushes.Black, new PointF((float)(num2 + k * num) + ((float)num - GetSizeOfText(e.Graphics, text, PxFont("Arial", 12f, FontStyle.Bold)).Width) / 2f, 70f + (30f - GetSizeOfText(e.Graphics, text, PxFont("Arial", 12f, FontStyle.Bold)).Height) / 2f));
			}
			for (int l = 0; l <= 6; l++)
			{
				for (int m = 0; m <= 5; m++)
				{
					if (arr[m, l] == 0)
					{
						continue;
					}
					if (m == 0 && l < stday.Y)
					{
						e.Graphics.DrawString(arr[m, l].ToString(), PxFont("Arial", 16f, FontStyle.Bold), new SolidBrush(Color.FromArgb(127, Color.Black)), new PointF(num2 + num * l, 100 + num * m));
						if (dt.Month > 1)
						{
							e.Graphics.DrawString(Solar2Lunar(arr[m, l], dt.Month - 1, dt.Year).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular), new SolidBrush(Color.FromArgb(150, Color.Blue)), new PointF((float)(num2 + num * l + num) - GetSizeOfText(e.Graphics, Solar2Lunar(arr[m, l], dt.Month - 1, dt.Year).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular)).Width, (float)(100 + num * m + num) - GetSizeOfText(e.Graphics, Solar2Lunar(arr[m, l], dt.Month - 1, dt.Year).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular)).Height));
						}
						else
						{
							e.Graphics.DrawString(Solar2Lunar(arr[m, l], 12, dt.Year - 1).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular), new SolidBrush(Color.FromArgb(150, Color.Blue)), new PointF((float)(num2 + num * l + num) - GetSizeOfText(e.Graphics, Solar2Lunar(arr[m, l], 12, dt.Year - 1).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular)).Width, (float)(100 + num * m + num) - GetSizeOfText(e.Graphics, Solar2Lunar(arr[m, l], 12, dt.Year - 1).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular)).Height));
						}
						continue;
					}
					if (m == enday.X && l > enday.Y)
					{
						e.Graphics.DrawString(arr[m, l].ToString(), PxFont("Arial", 16f, FontStyle.Bold), new SolidBrush(Color.FromArgb(127, Color.Black)), new PointF(num2 + num * l, 100 + num * m));
						if (dt.Month < 12)
						{
							e.Graphics.DrawString(Solar2Lunar(arr[m, l], dt.Month + 1, dt.Year).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular), new SolidBrush(Color.FromArgb(150, Color.Blue)), new PointF((float)(num2 + num * l + num) - GetSizeOfText(e.Graphics, Solar2Lunar(arr[m, l], dt.Month + 1, dt.Year).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular)).Width, (float)(100 + num * m + num) - GetSizeOfText(e.Graphics, Solar2Lunar(arr[m, l], dt.Month + 1, dt.Year).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular)).Height));
						}
						else
						{
							e.Graphics.DrawString(Solar2Lunar(arr[m, l], 1, dt.Year + 1).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular), new SolidBrush(Color.FromArgb(150, Color.Blue)), new PointF((float)(num2 + num * l + num) - GetSizeOfText(e.Graphics, Solar2Lunar(arr[m, l], 1, dt.Year + 1).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular)).Width, (float)(100 + num * m + num) - GetSizeOfText(e.Graphics, Solar2Lunar(arr[m, l], 1, dt.Year + 1).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular)).Height));
						}
						continue;
					}
					e.Graphics.DrawString(arr[m, l].ToString(), PxFont("Arial", 16f, FontStyle.Bold), Brushes.Black, new PointF(num2 + num * l, 100 + num * m));
					if (l == stday.Y && m == 0)
					{
						e.Graphics.DrawString(Solar2Lunar(arr[m, l], dt.Month, dt.Year).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular), Brushes.Blue, new PointF((float)(num2 + num * l + num) - GetSizeOfText(e.Graphics, Solar2Lunar(arr[m, l], dt.Month, dt.Year).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular)).Width, (float)(100 + num * m + num) - GetSizeOfText(e.Graphics, Solar2Lunar(arr[m, l], dt.Month, dt.Year).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular)).Height));
					}
					else if (Solar2Lunar(arr[m, l], dt.Month, dt.Year).ToString().Trim().Substring(0, 2) == "01")
					{
						string text2 = Solar2Lunar(arr[m, l], dt.Month, dt.Year).ToString().Trim().Substring(0, 2);
						text2 = text2 + "/" + Solar2Lunar(arr[m, l], dt.Month, dt.Year).ToString().Trim().Substring(3, 2);
						e.Graphics.DrawString(text2, PxFont("Arial", 10f, FontStyle.Regular), Brushes.Blue, new PointF((float)(num2 - 15 + num * l + num) - GetSizeOfText(e.Graphics, Solar2Lunar(arr[m, l], dt.Month, dt.Year).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular)).Width, (float)(100 + num * m + num) - GetSizeOfText(e.Graphics, Solar2Lunar(arr[m, l], dt.Month, dt.Year).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular)).Height));
					}
					else
					{
						e.Graphics.DrawString(Solar2Lunar(arr[m, l], dt.Month, dt.Year).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular), Brushes.Blue, new PointF((float)(num2 + num * l + num) - GetSizeOfText(e.Graphics, Solar2Lunar(arr[m, l], dt.Month, dt.Year).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular)).Width, (float)(100 + num * m + num) - GetSizeOfText(e.Graphics, Solar2Lunar(arr[m, l], dt.Month, dt.Year).ToString().Trim().Substring(0, 2), PxFont("Arial", 10f, FontStyle.Regular)).Height));
					}
					if (arr[m, l].ToString("00") + "/" + dt.Month.ToString("00") + "/" + dt.Year == DateTime.Today.ToString("dd/MM/yyyy"))
					{
						e.Graphics.DrawString(arr[m, l].ToString(), PxFont("Arial", 16f, FontStyle.Bold), Brushes.Red, new PointF(num2 + num * l, 100 + num * m));
					}
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
		}
	}

	private int GetThufromNgay(DateTime dt)
	{
		return dt.DayOfWeek switch
		{
			DayOfWeek.Monday => 0, 
			DayOfWeek.Tuesday => 1, 
			DayOfWeek.Wednesday => 2, 
			DayOfWeek.Thursday => 3, 
			DayOfWeek.Friday => 4, 
			DayOfWeek.Saturday => 5, 
			DayOfWeek.Sunday => 6, 
			_ => -1, 
		};
	}

	private void ResetArray()
	{
		for (int i = 0; i < 6; i++)
		{
			for (int j = 0; j < 7; j++)
			{
				arr[i, j] = 0;
			}
		}
	}

	private void Previous_Click(object sender, EventArgs e)
	{
		if (pictureBox1.Visible)
		{
			dt = dt.AddDays(-1.0);
			thangNam = "THÁNG " + dt.Month;
			ngay = dt.Day.ToString();
			thu = GetThu(dt);
			id++;
			if (id >= danhngonQ.Length)
			{
				id = 0;
			}
			danhngon = WrapText(danhngonQ[id], pictureBox1.Width - 40, new Font(Font.Name, 10f, FontStyle.Italic));
			pictureBox1.Invalidate();
		}
		else
		{
			dt = dt.AddMonths(-1);
			pictureBox2.Invalidate();
		}
	}

	private void Next_Click(object sender, EventArgs e)
	{
		if (pictureBox1.Visible)
		{
			dt = dt.AddDays(1.0);
			id++;
			thangNam = "THÁNG " + dt.Month;
			ngay = dt.Day.ToString();
			thu = GetThu(dt);
			id++;
			if (id >= danhngonQ.Length)
			{
				id = 0;
			}
			danhngon = WrapText(danhngonQ[id], pictureBox1.Width - 40, new Font(Font.Name, 10f, FontStyle.Italic));
			pictureBox1.Invalidate();
		}
		else
		{
			dt = dt.AddMonths(1);
			pictureBox2.Invalidate();
		}
	}

	private void NgayHienTai_Click(object sender, EventArgs e)
	{
		if (!pictureBox1.Visible)
		{
			pictureBox1.Visible = true;
			pictureBox2.Visible = false;
		}
		id++;
		if (id >= danhngonQ.Length)
		{
			id = 0;
		}
		danhngon = WrapText(danhngonQ[id], pictureBox1.Width - 40, new Font(Font.Name, 10f, FontStyle.Italic));
		dt = DateTime.Today;
		thangNam = "THÁNG " + dt.Month;
		ngay = dt.Day.ToString();
		thu = GetThu(dt);
		pictureBox1.Invalidate();
	}

	private void LichVanNien_FormClosed(object sender, FormClosedEventArgs e)
	{
		timer1.Stop();
	}

	private void LichThang_Click(object sender, EventArgs e)
	{
		pictureBox1.Visible = false;
		pictureBox2.Visible = true;
		pictureBox2.Invalidate();
	}

	private void FillData()
	{
		ResetArray();
		int num = 0;
		int num2 = ((!(dt.Day.ToString("00") == dt.ToString().Split('/')[0].Trim())) ? GetThufromNgay(DateTime.Parse(dt.Month + "/01/" + dt.Year)) : GetThufromNgay(DateTime.Parse("01/" + dt.Month + "/" + dt.Year)));
		stday = new Point(0, num2);
		for (int i = 0; i < num2; i++)
		{
			if (dt.Month >= 2)
			{
				arr[0, i] = DateTime.DaysInMonth(dt.Year, dt.Month - 1) - num2 + i + 1;
			}
			else
			{
				arr[0, i] = DateTime.DaysInMonth(dt.Year - 1, 12) - num2 + i + 1;
			}
		}
		for (int j = 1; j <= DateTime.DaysInMonth(dt.Year, dt.Month); j++)
		{
			arr[num, num2] = j;
			enday = new Point(num, num2);
			if (num2 == 6)
			{
				num++;
				num2 = 0;
			}
			else
			{
				num2++;
			}
		}
		if (arr[num - 1, 6] != DateTime.DaysInMonth(dt.Year, dt.Month))
		{
			for (int k = num2; k <= 6; k++)
			{
				arr[num, k] = k - num2 + 1;
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Tienich.GD_Tienich_LichVanNien));
        this.pic_CLose = new System.Windows.Forms.PictureBox();
		this.pic_Minimize = new System.Windows.Forms.PictureBox();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.panel1 = new System.Windows.Forms.Panel();
		this.LichThang = new System.Windows.Forms.PictureBox();
		this.NgayHienTai = new System.Windows.Forms.PictureBox();
		this.Next = new System.Windows.Forms.PictureBox();
		this.Previous = new System.Windows.Forms.PictureBox();
		this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.timer1 = new System.Windows.Forms.Timer(this.components);
		this.pictureBox2 = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.pic_CLose).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pic_Minimize).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		this.panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.LichThang).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.NgayHienTai).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Next).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Previous).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
		base.SuspendLayout();
		this.pic_CLose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.pic_CLose.Image = Icons.close_f;
		this.pic_CLose.Location = new System.Drawing.Point(356, 4);
		this.pic_CLose.Name = "pic_CLose";
		this.pic_CLose.Size = new System.Drawing.Size(16, 16);
		this.pic_CLose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.pic_CLose.TabIndex = 2;
		this.pic_CLose.TabStop = false;
		this.pic_CLose.Click += new System.EventHandler(pic_CLose_Click);
		this.pic_CLose.MouseLeave += new System.EventHandler(pic_CLose_MouseLeave);
		this.pic_CLose.MouseMove += new System.Windows.Forms.MouseEventHandler(pic_CLose_MouseMove);
		this.pic_Minimize.Image = Icons.Minimize1;
		this.pic_Minimize.Location = new System.Drawing.Point(332, 4);
		this.pic_Minimize.Name = "pic_Minimize";
		this.pic_Minimize.Size = new System.Drawing.Size(16, 16);
		this.pic_Minimize.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.pic_Minimize.TabIndex = 3;
		this.pic_Minimize.TabStop = false;
		this.pic_Minimize.Click += new System.EventHandler(pic_Minimize_Click);
		this.pic_Minimize.MouseLeave += new System.EventHandler(pic_Minimize_MouseLeave);
		this.pic_Minimize.MouseMove += new System.Windows.Forms.MouseEventHandler(pic_Minimize_MouseMove);
		this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pictureBox1.Location = new System.Drawing.Point(0, 0);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(384, 542);
		this.pictureBox1.TabIndex = 0;
		this.pictureBox1.TabStop = false;
		this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(pictureBox1_Paint);
		this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(pictureBox1_MouseDown);
		this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(pictureBox1_MouseMove);
		this.panel1.BackColor = System.Drawing.Color.FromArgb(0, 44, 81);
		this.panel1.Controls.Add(this.LichThang);
		this.panel1.Controls.Add(this.NgayHienTai);
		this.panel1.Controls.Add(this.Next);
		this.panel1.Controls.Add(this.Previous);
		this.panel1.Location = new System.Drawing.Point(2, 518);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(382, 24);
		this.panel1.TabIndex = 8;
		this.LichThang.BackgroundImage = (System.Drawing.Image)resources.GetObject("LichThang.BackgroundImage");
		this.LichThang.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this.LichThang.Location = new System.Drawing.Point(99, 0);
		this.LichThang.Name = "LichThang";
		this.LichThang.Size = new System.Drawing.Size(26, 25);
		this.LichThang.TabIndex = 3;
		this.LichThang.TabStop = false;
		this.toolTip1.SetToolTip(this.LichThang, "Lịch theo tháng");
		this.LichThang.Click += new System.EventHandler(LichThang_Click);
		this.NgayHienTai.BackgroundImage = (System.Drawing.Image)resources.GetObject("NgayHienTai.BackgroundImage");
		this.NgayHienTai.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this.NgayHienTai.Location = new System.Drawing.Point(67, 0);
		this.NgayHienTai.Name = "NgayHienTai";
		this.NgayHienTai.Size = new System.Drawing.Size(26, 25);
		this.NgayHienTai.TabIndex = 2;
		this.NgayHienTai.TabStop = false;
		this.toolTip1.SetToolTip(this.NgayHienTai, "Ngày hiện tại");
		this.NgayHienTai.Click += new System.EventHandler(NgayHienTai_Click);
		this.Next.BackgroundImage = (System.Drawing.Image)resources.GetObject("Next.BackgroundImage");
		this.Next.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this.Next.Location = new System.Drawing.Point(35, 0);
		this.Next.Name = "Next";
		this.Next.Size = new System.Drawing.Size(26, 25);
		this.Next.TabIndex = 1;
		this.Next.TabStop = false;
		this.toolTip1.SetToolTip(this.Next, "Next day");
		this.Next.Click += new System.EventHandler(Next_Click);
		this.Previous.BackgroundImage = (System.Drawing.Image)resources.GetObject("Previous.BackgroundImage");
		this.Previous.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this.Previous.Location = new System.Drawing.Point(3, 0);
		this.Previous.Name = "Previous";
		this.Previous.Size = new System.Drawing.Size(26, 25);
		this.Previous.TabIndex = 0;
		this.Previous.TabStop = false;
		this.toolTip1.SetToolTip(this.Previous, "Previous day");
		this.Previous.Click += new System.EventHandler(Previous_Click);
		this.timer1.Interval = 1000;
		this.timer1.Tick += new System.EventHandler(timer1_Tick);
		this.pictureBox2.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
		this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pictureBox2.Location = new System.Drawing.Point(0, 0);
		this.pictureBox2.Name = "pictureBox2";
		this.pictureBox2.Size = new System.Drawing.Size(384, 542);
		this.pictureBox2.TabIndex = 9;
		this.pictureBox2.TabStop = false;
		this.pictureBox2.Visible = false;
		this.pictureBox2.Paint += new System.Windows.Forms.PaintEventHandler(LichBan_Paint);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(384, 542);
		base.Controls.Add(this.pic_CLose);
		base.Controls.Add(this.panel1);
		base.Controls.Add(this.pic_Minimize);
		base.Controls.Add(this.pictureBox1);
		base.Controls.Add(this.pictureBox2);
		this.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ForeColor = System.Drawing.Color.Blue;
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "LichVanNien";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "LichVanNien";
		base.Load += new System.EventHandler(LichVanNien_Load);
		((System.ComponentModel.ISupportInitialize)this.pic_CLose).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pic_Minimize).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		this.panel1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.LichThang).EndInit();
		((System.ComponentModel.ISupportInitialize)this.NgayHienTai).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Next).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Previous).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
