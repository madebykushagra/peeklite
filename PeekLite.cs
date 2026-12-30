// Made by Kushagra
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: AssemblyVersion("0.0.0.0")]
internal static class Native
{
	public delegate IntPtr HookProc(int code, IntPtr wParam, IntPtr lParam);

	public struct GuiInfo
	{
		public int size;

		public int flags;

		public IntPtr active;

		public IntPtr focus;

		public IntPtr capture;

		public IntPtr menuOwner;

		public IntPtr moveSize;

		public IntPtr caret;

		public int left;

		public int top;

		public int right;

		public int bottom;
	}

	[DllImport("user32.dll")]
	public static extern IntPtr SetWindowsHookEx(int id, HookProc proc, IntPtr module, uint thread);

	[DllImport("user32.dll")]
	public static extern bool UnhookWindowsHookEx(IntPtr hook);

	[DllImport("user32.dll")]
	public static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr wParam, IntPtr lParam);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	public static extern IntPtr GetModuleHandle(string name);

	[DllImport("user32.dll")]
	public static extern bool GetGUIThreadInfo(uint thread, ref GuiInfo info);

	[DllImport("user32.dll")]
	public static extern short GetAsyncKeyState(int key);

	[DllImport("user32.dll")]
	public static extern uint GetWindowThreadProcessId(IntPtr h, IntPtr pid);

	[DllImport("user32.dll")]
	public static extern bool AttachThreadInput(uint from, uint to, bool attach);

	[DllImport("user32.dll")]
	public static extern bool BringWindowToTop(IntPtr h);

	[DllImport("kernel32.dll")]
	public static extern uint GetCurrentThreadId();

	[DllImport("user32.dll")]
	public static extern bool RegisterHotKey(IntPtr h, int id, uint mods, uint vk);

	[DllImport("user32.dll")]
	public static extern bool UnregisterHotKey(IntPtr h, int id);

	[DllImport("user32.dll")]
	public static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	public static extern bool SetForegroundWindow(IntPtr h);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	public static extern int GetClassName(IntPtr h, StringBuilder s, int max);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	public static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string cls, string title);

	[DllImport("user32.dll")]
	public static extern bool SetProcessDPIAware();

	[DllImport("dwmapi.dll")]
	public static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);

	[DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
	public static extern int SetWindowTheme(IntPtr h, string app, string ids);
}
[ComImport]
[Guid("6D5140C1-7436-11CE-8034-00AA006009FA")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IComServiceProvider
{
	[PreserveSig]
	int QueryService(ref Guid service, ref Guid iid, [MarshalAs(UnmanagedType.IUnknown)] out object obj);
}
[ComImport]
[Guid("000214E2-0000-0000-C000-000000000046")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IShellBrowserWindow
{
	[PreserveSig]
	int GetWindow(out IntPtr hwnd);
}
internal static class Selection
{
	private static object Call(object o, string name, params object[] args)
	{
		return o.GetType().InvokeMember(name, BindingFlags.InvokeMethod | BindingFlags.GetProperty, null, o, args);
	}

	public static string Get()
	{
		try
		{
			IntPtr foregroundWindow = Native.GetForegroundWindow();
			StringBuilder stringBuilder = new StringBuilder(256);
			Native.GetClassName(foregroundWindow, stringBuilder, 256);
			string text = stringBuilder.ToString();
			object o = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application"));
			object obj = Call(o, "Windows");
			if (text == "Progman" || text == "WorkerW")
			{
				object[] args = new object[5] { 0, null, 8, 0, 1 };
				ParameterModifier parameterModifier = new ParameterModifier(5);
				parameterModifier[3] = true;
				object window = obj.GetType().InvokeMember("FindWindowSW", BindingFlags.InvokeMethod, null, obj, args, new ParameterModifier[1] { parameterModifier }, null, null);
				return FirstSelected(window);
			}
			if (text != "CabinetWClass")
			{
				return null;
			}
			IntPtr intPtr = Native.FindWindowEx(foregroundWindow, IntPtr.Zero, "ShellTabWindowClass", null);
			int num = (int)Call(obj, "Count");
			for (int i = 0; i < num; i++)
			{
				object obj2 = Call(obj, "Item", i);
				if (obj2 != null && Convert.ToInt64(Call(obj2, "HWND")) == foregroundWindow.ToInt64() && (!(intPtr != IntPtr.Zero) || IsTab(obj2, intPtr)))
				{
					return FirstSelected(obj2);
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private static bool IsTab(object window, IntPtr tab)
	{
		try
		{
			Guid service = new Guid("4C96BE40-915C-11CF-99D3-00AA004AE837");
			Guid iid = typeof(IShellBrowserWindow).GUID;
			object obj;
			((IComServiceProvider)window).QueryService(ref service, ref iid, out obj);
			IntPtr hwnd;
			((IShellBrowserWindow)obj).GetWindow(out hwnd);
			return hwnd == tab;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static string FirstSelected(object window)
	{
		if (window == null)
		{
			return null;
		}
		object o = Call(Call(window, "Document"), "SelectedItems");
		if ((int)Call(o, "Count") == 0)
		{
			return null;
		}
		return (string)Call(Call(o, "Item", 0), "Path");
	}
}
internal class Pdf
{
	private object doc;

	public int Pages;

	private static Type WinRt(string name, string ns)
	{
		return Type.GetType(name + ", " + ns + ", ContentType=WindowsRuntime", true);
	}

	private static Assembly Bridge()
	{
		return Assembly.Load("System.Runtime.WindowsRuntime, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");
	}

	private static object Await(object op, Type result)
	{
		string text = ((!(result == null)) ? "IAsyncOperation`1" : "IAsyncAction");
		MethodInfo[] methods = Bridge().GetType("System.WindowsRuntimeSystemExtensions").GetMethods();
		foreach (MethodInfo methodInfo in methods)
		{
			ParameterInfo[] parameters = methodInfo.GetParameters();
			if (!(methodInfo.Name != "AsTask") && parameters.Length == 1 && !(parameters[0].ParameterType.Name != text))
			{
				MethodInfo methodInfo2 = ((!(result == null)) ? methodInfo.MakeGenericMethod(result) : methodInfo);
				Task task = (Task)methodInfo2.Invoke(null, new object[1] { op });
				task.Wait();
				return (!(result == null)) ? task.GetType().GetProperty("Result").GetValue(task, null) : null;
			}
		}
		throw new NotSupportedException("Windows PDF support is not available.");
	}

	private static void Background(ThreadStart work)
	{
		Exception error = null;
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				work();
			}
			catch (Exception ex)
			{
				error = ex;
			}
		});
		thread.SetApartmentState(ApartmentState.MTA);
		thread.Start();
		thread.Join();
		if (error != null)
		{
			throw error;
		}
	}

	public static Pdf Open(string path)
	{
		Pdf pdf = new Pdf();
		Background(delegate
		{
			Type type = WinRt("Windows.Storage.StorageFile", "Windows.Storage");
			Type type2 = WinRt("Windows.Data.Pdf.PdfDocument", "Windows.Data.Pdf");
			object obj = Await(type.GetMethod("GetFileFromPathAsync").Invoke(null, new object[1] { path }), type);
			MethodInfo method = type2.GetMethod("LoadFromFileAsync", new Type[1] { type });
			pdf.doc = Await(method.Invoke(null, new object[1] { obj }), type2);
			pdf.Pages = Convert.ToInt32(type2.GetProperty("PageCount").GetValue(pdf.doc, null));
		});
		return pdf;
	}

	public Image Render(int index, int width)
	{
		Image result = null;
		Background(delegate
		{
			object obj = doc.GetType().GetMethod("GetPage").Invoke(doc, new object[1] { (uint)index });
			Type type = WinRt("Windows.Storage.Streams.InMemoryRandomAccessStream", "Windows.Storage.Streams");
			Type type2 = WinRt("Windows.Data.Pdf.PdfPageRenderOptions", "Windows.Data.Pdf");
			object obj2 = Activator.CreateInstance(type);
			object obj3 = Activator.CreateInstance(type2);
			type2.GetProperty("DestinationWidth").SetValue(obj3, (uint)width, null);
			MethodInfo method = obj.GetType().GetMethod("RenderToStreamAsync", new Type[2]
			{
				WinRt("Windows.Storage.Streams.IRandomAccessStream", "Windows.Storage.Streams"),
				type2
			});
			Await(method.Invoke(obj, new object[2] { obj2, obj3 }), null);
			object obj4 = type.GetMethod("GetInputStreamAt").Invoke(obj2, new object[1] { 0uL });
			Type type3 = Bridge().GetType("System.IO.WindowsRuntimeStreamExtensions");
			MethodInfo method2 = type3.GetMethod("AsStreamForRead", new Type[1] { WinRt("Windows.Storage.Streams.IInputStream", "Windows.Storage.Streams") });
			using (Stream stream = (Stream)method2.Invoke(null, new object[1] { obj4 }))
			{
				using (Image original = Image.FromStream(stream))
				{
					result = new Bitmap(original);
				}
			}
			((IDisposable)obj2).Dispose();
			((IDisposable)obj).Dispose();
		});
		return result;
	}
}
internal static class Settings
{
	private const string Key = "Software\\PeekLite";

	private const string RunKey = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";

	public static int Hotkey
	{
		get
		{
			return Read("Hotkey", 0);
		}
		set
		{
			Write("Hotkey", value);
		}
	}

	public static bool CloseOnClickAway
	{
		get
		{
			return Read("CloseOnClickAway", 1) == 1;
		}
		set
		{
			Write("CloseOnClickAway", value ? 1 : 0);
		}
	}

	public static bool StartWithWindows
	{
		get
		{
			using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run"))
			{
				return registryKey.GetValue("PeekLite") != null;
			}
		}
		set
		{
			using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run"))
			{
				if (value)
				{
					registryKey.SetValue("PeekLite", "\"" + Application.ExecutablePath + "\"");
				}
				else
				{
					registryKey.DeleteValue("PeekLite", false);
				}
			}
		}
	}

	private static int Read(string name, int fallback)
	{
		using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\PeekLite"))
		{
			return Convert.ToInt32(registryKey.GetValue(name, fallback));
		}
	}

	private static void Write(string name, int value)
	{
		using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\PeekLite"))
		{
			registryKey.SetValue(name, value, RegistryValueKind.DWord);
		}
	}
}
internal class ZoomView : Control
{
	private Image image;

	private float zoom = 1f;

	private PointF pan;

	private Point last;

	public Action<int> PageTurn;

	public Action Changed;

	public Image Image
	{
		get
		{
			return image;
		}
	}

	public int Percent
	{
		get
		{
			return (int)Math.Round(FitScale() * zoom * 100f);
		}
	}

	public bool Zoomed
	{
		get
		{
			return zoom > 1.001f;
		}
	}

	public ZoomView()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
		BackColor = Color.Black;
		Dock = DockStyle.Fill;
	}

	public void SetImage(Image img)
	{
		Release();
		image = img;
		if (ImageAnimator.CanAnimate(image))
		{
			ImageAnimator.Animate(image, Frame);
		}
		Reset();
	}

	private void Frame(object sender, EventArgs e)
	{
		Invalidate();
	}

	private void Release()
	{
		if (image != null)
		{
			ImageAnimator.StopAnimate(image, Frame);
			image.Dispose();
			image = null;
		}
	}

	private float FitScale()
	{
		if (image == null)
		{
			return 1f;
		}
		return Math.Min(1f, Math.Min((float)base.Width / (float)image.Width, (float)base.Height / (float)image.Height));
	}

	public void Reset()
	{
		zoom = 1f;
		pan = PointF.Empty;
		Redraw();
	}

	public void Rotate()
	{
		if (image != null)
		{
			ImageAnimator.StopAnimate(image, Frame);
			image.RotateFlip(RotateFlipType.Rotate90FlipNone);
			Reset();
		}
	}

	public void ZoomBy(float factor, Point at)
	{
		float num = Math.Max(1f, Math.Min(20f, zoom * factor));
		float num2 = num / zoom;
		float num3 = (float)at.X - (float)base.Width / 2f;
		float num4 = (float)at.Y - (float)base.Height / 2f;
		pan = new PointF(num3 - (num3 - pan.X) * num2, num4 - (num4 - pan.Y) * num2);
		zoom = num;
		Redraw();
	}

	private void Redraw()
	{
		if (image != null)
		{
			float num = FitScale() * zoom;
			float num2 = Math.Max(0f, ((float)image.Width * num - (float)base.Width) / 2f);
			float num3 = Math.Max(0f, ((float)image.Height * num - (float)base.Height) / 2f);
			pan = new PointF(Math.Max(0f - num2, Math.Min(num2, pan.X)), Math.Max(0f - num3, Math.Min(num3, pan.Y)));
		}
		Invalidate();
		if (Changed != null)
		{
			Changed();
		}
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		Redraw();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		e.Graphics.Clear(BackColor);
		if (image != null)
		{
			ImageAnimator.UpdateFrames(image);
			float num = FitScale() * zoom;
			float num2 = (float)image.Width * num;
			float num3 = (float)image.Height * num;
			e.Graphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
			e.Graphics.DrawImage(image, ((float)base.Width - num2) / 2f + pan.X, ((float)base.Height - num3) / 2f + pan.Y, num2, num3);
		}
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 522)
		{
			long num = m.WParam.ToInt64();
			long num2 = m.LParam.ToInt64();
			int num3 = (short)((num >> 16) & 0xFFFF);
			bool flag = (num & 8) != 0;
			Point at = PointToClient(new Point((short)(num2 & 0xFFFF), (short)((num2 >> 16) & 0xFFFF)));
			if (flag || PageTurn == null)
			{
				ZoomBy((float)Math.Pow(1.2, (double)num3 / 120.0), at);
			}
			else if (Zoomed)
			{
				pan.Y += num3;
				Redraw();
			}
			else
			{
				PageTurn((num3 < 0) ? 1 : (-1));
			}
		}
		else
		{
			base.WndProc(ref m);
		}
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		Focus();
		last = e.Location;
		base.OnMouseDown(e);
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			pan = new PointF(pan.X + (float)e.X - (float)last.X, pan.Y + (float)e.Y - (float)last.Y);
			last = e.Location;
			Redraw();
		}
		base.OnMouseMove(e);
	}

	protected override void OnMouseDoubleClick(MouseEventArgs e)
	{
		if (Zoomed)
		{
			Reset();
		}
		else
		{
			ZoomBy(2.5f, e.Location);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			Release();
		}
		base.Dispose(disposing);
	}
}
internal class ZoomText : TextBox
{
	public void ZoomBy(int steps)
	{
		float emSize = ((steps != 0) ? Math.Max(7f, Math.Min(36f, Font.Size + (float)steps)) : 10.5f);
		Font font = Font;
		Font = new Font("Consolas", emSize);
		font.Dispose();
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 522 && (m.WParam.ToInt64() & 8) != 0)
		{
			ZoomBy(((short)((m.WParam.ToInt64() >> 16) & 0xFFFF) > 0) ? 1 : (-1));
		}
		else
		{
			base.WndProc(ref m);
		}
	}
}
internal class PreviewForm : Form
{
	private const int TextLimit = 1048576;

	private static readonly string[] ImageTypes = new string[8] { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tif", ".tiff", ".ico" };

	private string path;

	private Panel body = new Panel();

	private Label info = new Label();

	private ZoomView picture;

	private ZoomText textBox;

	private MemoryStream imageData;

	private string details = "";

	private bool full;

	private Pdf pdf;

	private int page;

	public PreviewForm()
	{
		BackColor = Color.Black;
		ForeColor = Color.White;
		Font = new Font("Segoe UI", 9f);
		base.KeyPreview = true;
		base.ShowInTaskbar = true;
		base.StartPosition = FormStartPosition.Manual;
		Rectangle workingArea = Screen.FromPoint(Cursor.Position).WorkingArea;
		base.ClientSize = new Size(workingArea.Width * 55 / 100, workingArea.Height * 75 / 100);
		MinimumSize = new Size(360, 260);
		try
		{
			base.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		}
		catch (Exception)
		{
		}
		body.Dock = DockStyle.Fill;
		info.Dock = DockStyle.Bottom;
		info.Height = 26;
		info.TextAlign = ContentAlignment.MiddleCenter;
		info.ForeColor = Color.FromArgb(150, 150, 150);
		base.Controls.Add(body);
		base.Controls.Add(info);
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		try
		{
			int val = 1;
			Native.DwmSetWindowAttribute(base.Handle, 20, ref val, 4);
		}
		catch (Exception)
		{
		}
	}

	protected override void OnDeactivate(EventArgs e)
	{
		base.OnDeactivate(e);
		if (Settings.CloseOnClickAway)
		{
			BeginInvoke(new MethodInvoker(base.Close));
		}
	}

	public void ComeToFront()
	{
		base.TopMost = true;
		uint windowThreadProcessId = Native.GetWindowThreadProcessId(Native.GetForegroundWindow(), IntPtr.Zero);
		uint currentThreadId = Native.GetCurrentThreadId();
		bool flag = windowThreadProcessId != currentThreadId && Native.AttachThreadInput(currentThreadId, windowThreadProcessId, true);
		Native.BringWindowToTop(base.Handle);
		Native.SetForegroundWindow(base.Handle);
		Activate();
		if (flag)
		{
			Native.AttachThreadInput(currentThreadId, windowThreadProcessId, false);
		}
		if (picture != null)
		{
			picture.Focus();
		}
	}

	public void ShowFile(string file)
	{
		Clear();
		path = file;
		Text = Path.GetFileName(file);
		try
		{
			if (Directory.Exists(file))
			{
				Message("Folder\n\n" + file);
				return;
			}
			string text = Path.GetExtension(file).ToLowerInvariant();
			long length = new FileInfo(file).Length;
			info.Text = Size_(length);
			if (Array.IndexOf(ImageTypes, text) >= 0)
			{
				ShowImage(file);
			}
			else if (text == ".pdf")
			{
				pdf = Pdf.Open(file);
				ShowPage(0);
			}
			else
			{
				ShowText(file, length);
			}
			FitWindow();
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			while (ex2.InnerException != null)
			{
				ex2 = ex2.InnerException;
			}
			Message("Can't preview this file.\n\n" + ex2.Message + "\n\nPress Enter to open it.");
		}
	}

	private void FitWindow()
	{
		if (full || base.WindowState != 0)
		{
			return;
		}
		Rectangle workingArea = Screen.FromPoint(Cursor.Position).WorkingArea;
		int num = workingArea.Width * 80 / 100;
		int num2 = workingArea.Height * 85 / 100 - info.Height;
		Size size;
		if (picture != null && picture.Image != null)
		{
			Image image = picture.Image;
			double num3 = Math.Min(1.0, Math.Min((double)num / (double)image.Width, (double)num2 / (double)image.Height));
			if (pdf != null)
			{
				num3 = Math.Min((double)num / (double)image.Width, (double)num2 / (double)image.Height);
			}
			size = new Size((int)((double)image.Width * num3), (int)((double)image.Height * num3));
		}
		else
		{
			size = new Size(workingArea.Width * 55 / 100, workingArea.Height * 75 / 100);
		}
		if (size.Width < 640 && size.Height < 440)
		{
			size = new Size(Math.Min(640, num), Math.Min(440, num2));
		}
		base.ClientSize = new Size(Math.Max(360, size.Width), Math.Max(260, size.Height) + info.Height);
		base.Location = new Point(workingArea.X + (workingArea.Width - base.Width) / 2, workingArea.Y + Math.Max(0, (workingArea.Height - base.Height) / 2));
	}

	private static string Size_(long n)
	{
		if (n < 1024)
		{
			return n + " B";
		}
		if (n < 1048576)
		{
			return ((double)n / 1024.0).ToString("0.#") + " KB";
		}
		return ((double)n / 1048576.0).ToString("0.#") + " MB";
	}

	private void Message(string text)
	{
		Label label = new Label();
		label.Dock = DockStyle.Fill;
		label.TextAlign = ContentAlignment.MiddleCenter;
		label.Text = text;
		body.Controls.Add(label);
	}

	private void SetPicture(Image img)
	{
		if (picture == null)
		{
			picture = new ZoomView();
			if (pdf != null)
			{
				picture.PageTurn = delegate(int d)
				{
					ShowPage(page + d);
				};
			}
			picture.Changed = UpdateInfo;
			body.Controls.Add(picture);
			picture.Focus();
		}
		picture.SetImage(img);
	}

	private void UpdateInfo()
	{
		if (picture != null)
		{
			info.Text = details + "     " + picture.Percent + "%";
		}
	}

	private void ShowImage(string file)
	{
		imageData = new MemoryStream(File.ReadAllBytes(file));
		Image image = Image.FromStream(imageData);
		details = image.Width + " × " + image.Height + "   " + info.Text;
		if (Array.IndexOf(image.PropertyIdList, 274) >= 0)
		{
			int num = image.GetPropertyItem(274).Value[0];
			if (num == 3)
			{
				image.RotateFlip(RotateFlipType.Rotate180FlipNone);
			}
			if (num == 6)
			{
				image.RotateFlip(RotateFlipType.Rotate90FlipNone);
			}
			if (num == 8)
			{
				image.RotateFlip(RotateFlipType.Rotate270FlipNone);
			}
		}
		double num2 = 4096.0 / (double)Math.Max(image.Width, image.Height);
		if (num2 < 1.0 && !file.EndsWith(".gif", StringComparison.OrdinalIgnoreCase))
		{
			Bitmap bitmap = new Bitmap(image, Math.Max(1, (int)((double)image.Width * num2)), Math.Max(1, (int)((double)image.Height * num2)));
			image.Dispose();
			imageData.Dispose();
			imageData = null;
			image = bitmap;
		}
		SetPicture(image);
	}

	private void ShowPage(int index)
	{
		if (pdf == null || index < 0 || index >= pdf.Pages)
		{
			return;
		}
		try
		{
			SetPicture(pdf.Render(index, Math.Min(2400, Math.Max(1200, body.Width * 2))));
		}
		catch (Exception)
		{
			info.Text = "Can't show page " + (index + 1);
			if (picture == null)
			{
				throw;
			}
			return;
		}
		page = index;
		details = "Page " + (page + 1) + " of " + pdf.Pages;
		UpdateInfo();
	}

	private void ShowText(string file, long size)
	{
		byte[] array;
		using (FileStream fileStream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
		{
			array = new byte[(int)Math.Min(fileStream.Length, 1048576L)];
			int num;
			for (int i = 0; i < array.Length; i += num)
			{
				if ((num = fileStream.Read(array, i, array.Length - i)) <= 0)
				{
					break;
				}
			}
		}
		if ((array.Length <= 1 || ((array[0] != byte.MaxValue || array[1] != 254) && (array[0] != 254 || array[1] != byte.MaxValue))) && Array.IndexOf(array, (byte)0, 0, Math.Min(array.Length, 8000)) >= 0)
		{
			Message("No preview for this type.\n\nPress Enter to open it.");
			return;
		}
		string text;
		using (StreamReader streamReader = new StreamReader(new MemoryStream(array), Encoding.UTF8, true))
		{
			text = streamReader.ReadToEnd();
		}
		ZoomText box = new ZoomText();
		textBox = box;
		box.Multiline = true;
		box.ReadOnly = true;
		box.WordWrap = false;
		box.ScrollBars = ScrollBars.Both;
		box.MaxLength = int.MaxValue;
		box.BorderStyle = BorderStyle.None;
		box.BackColor = Color.Black;
		box.ForeColor = Color.FromArgb(230, 230, 230);
		box.Font = new Font("Consolas", 10.5f);
		box.Dock = DockStyle.Fill;
		box.Text = text.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", "\r\n");
		box.HandleCreated += delegate
		{
			try
			{
				Native.SetWindowTheme(box.Handle, "DarkMode_Explorer", null);
			}
			catch (Exception)
			{
			}
		};
		body.Controls.Add(box);
		box.Select(0, 0);
		if (size > 1048576)
		{
			info.Text += "   (showing the first 1 MB)";
		}
	}

	private void Step(int delta)
	{
		try
		{
			string[] files = Directory.GetFiles(Path.GetDirectoryName(path));
			Array.Sort(files, StringComparer.CurrentCultureIgnoreCase);
			List<string> list = new List<string>();
			string[] array = files;
			foreach (string item in array)
			{
				if ((File.GetAttributes(item) & FileAttributes.Hidden) == 0)
				{
					list.Add(item);
				}
			}
			if (list.Count != 0)
			{
				int num = list.IndexOf(path);
				ShowFile(list[((num + delta) % list.Count + list.Count) % list.Count]);
			}
		}
		catch (Exception)
		{
		}
	}

	private void Zoom(int steps)
	{
		if (textBox != null)
		{
			textBox.ZoomBy(steps);
		}
		else if (picture != null)
		{
			if (steps == 0)
			{
				picture.Reset();
			}
			else
			{
				picture.ZoomBy((steps <= 0) ? 0.8f : 1.25f, new Point(picture.Width / 2, picture.Height / 2));
			}
		}
	}

	private void ToggleFullScreen()
	{
		full = !full;
		if (full)
		{
			base.FormBorderStyle = FormBorderStyle.None;
			base.WindowState = FormWindowState.Maximized;
		}
		else
		{
			base.WindowState = FormWindowState.Normal;
			base.FormBorderStyle = FormBorderStyle.Sizable;
		}
		info.Visible = !full;
	}

	protected override bool ProcessCmdKey(ref Message msg, Keys key)
	{
		switch (key)
		{
		case Keys.Escape:
		case Keys.Space:
			Close();
			return true;
		case Keys.Left:
			Step(-1);
			return true;
		case Keys.Right:
			Step(1);
			return true;
		default:
			if (pdf != null && (key == Keys.Down || key == Keys.PageDown))
			{
				ShowPage(page + 1);
				return true;
			}
			if (pdf != null && (key == Keys.Up || key == Keys.PageUp))
			{
				ShowPage(page - 1);
				return true;
			}
			switch (key & Keys.KeyCode)
			{
			case Keys.Add:
			case Keys.Oemplus:
				Zoom(1);
				return true;
			case Keys.Subtract:
			case Keys.OemMinus:
				Zoom(-1);
				return true;
			case Keys.D0:
			case Keys.NumPad0:
				Zoom(0);
				return true;
			default:
				if (key == Keys.R && picture != null)
				{
					picture.Rotate();
					return true;
				}
				switch (key)
				{
				case Keys.F:
				case Keys.F11:
					ToggleFullScreen();
					return true;
				case Keys.C | Keys.Control:
					if (textBox == null && path != null)
					{
						StringCollection stringCollection = new StringCollection();
						stringCollection.Add(path);
						try
						{
							Clipboard.SetFileDropList(stringCollection);
							info.Text = "File copied";
						}
						catch (Exception)
						{
						}
						return true;
					}
					break;
				}
				if (key == Keys.Return)
				{
					try
					{
						Process.Start(path);
						Close();
					}
					catch (Exception)
					{
					}
					return true;
				}
				return base.ProcessCmdKey(ref msg, key);
			}
		}
	}

	private void Clear()
	{
		while (body.Controls.Count > 0)
		{
			body.Controls[0].Dispose();
		}
		picture = null;
		textBox = null;
		details = "";
		if (imageData != null)
		{
			imageData.Dispose();
		}
		imageData = null;
		pdf = null;
		info.Text = "";
	}

	protected override void OnFormClosed(FormClosedEventArgs e)
	{
		Clear();
		base.OnFormClosed(e);
	}
}
internal class TrayApp : Form
{
	private static readonly string[] HotkeyNames = new string[3] { "Space", "Ctrl + Space", "Ctrl + Shift + Space" };

	private static readonly uint[] HotkeyMods = new uint[3] { 0u, 2u, 6u };

	private NotifyIcon tray = new NotifyIcon();

	private PreviewForm preview;

	private Native.HookProc hookProc;

	private IntPtr hook;

	private Thread hookThread;

	private ApplicationContext hookLoop;

	private Control hookMarshal;

	private volatile IntPtr previewHandle;

	private bool swallowed;

	private const int HoldMs = 500;

	private bool openingPress;

	private int downAt;

	private bool IsOpen
	{
		get
		{
			return preview != null && !preview.IsDisposed;
		}
	}

	public TrayApp()
	{
		TrayApp trayApp = this;
		IntPtr handle = base.Handle;
		ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
		ToolStripMenuItem keys = new ToolStripMenuItem("Hotkey");
		for (int i = 0; i < HotkeyNames.Length; i++)
		{
			int choice = i;
			keys.DropDownItems.Add(HotkeyNames[i], null, delegate
			{
				Settings.Hotkey = choice;
				trayApp.Register();
			});
		}
		ToolStripMenuItem startup = new ToolStripMenuItem("Start with Windows");
		startup.Click += delegate
		{
			Settings.StartWithWindows = !Settings.StartWithWindows;
		};
		ToolStripMenuItem away = new ToolStripMenuItem("Close when I click away");
		away.Click += delegate
		{
			Settings.CloseOnClickAway = !Settings.CloseOnClickAway;
		};
		contextMenuStrip.Items.Add(keys);
		contextMenuStrip.Items.Add(startup);
		contextMenuStrip.Items.Add(away);
		contextMenuStrip.Items.Add(new ToolStripSeparator());
		contextMenuStrip.Items.Add("Made by Kushagra").Enabled = false;
		contextMenuStrip.Items.Add("Quit", null, delegate
		{
			trayApp.tray.Visible = false;
			Application.Exit();
		});
		contextMenuStrip.Opening += delegate
		{
			startup.Checked = Settings.StartWithWindows;
			away.Checked = Settings.CloseOnClickAway;
			for (int j = 0; j < keys.DropDownItems.Count; j++)
			{
				((ToolStripMenuItem)keys.DropDownItems[j]).Checked = j == Current();
			}
		};
		tray.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		tray.ContextMenuStrip = contextMenuStrip;
		tray.Visible = true;
		Register();
	}

	private static string ClassOf(IntPtr h)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		Native.GetClassName(h, stringBuilder, 256);
		return stringBuilder.ToString();
	}

	private static bool InFileList()
	{
		string text = ClassOf(Native.GetForegroundWindow());
		if (text != "CabinetWClass" && text != "Progman" && text != "WorkerW")
		{
			return false;
		}
		Native.GuiInfo info = default(Native.GuiInfo);
		info.size = Marshal.SizeOf(typeof(Native.GuiInfo));
		if (!Native.GetGUIThreadInfo(0u, ref info))
		{
			return false;
		}
		string text2 = ClassOf(info.focus);
		return text2 == "DirectUIHWND" || text2 == "SysListView32";
	}

	private static bool Down(Keys key)
	{
		return (Native.GetAsyncKeyState((int)key) & 0x8000) != 0;
	}

	private IntPtr Hook(int code, IntPtr wParam, IntPtr lParam)
	{
		if (code >= 0 && Marshal.ReadInt32(lParam) == 32)
		{
			int num = wParam.ToInt32();
			int time = Marshal.ReadInt32(lParam, 12);
			if (num == 257 && swallowed)
			{
				swallowed = false;
				BeginInvoke((MethodInvoker)delegate
				{
					SpaceUp(time);
				});
				return (IntPtr)1;
			}
			if (num == 256)
			{
				if (swallowed)
				{
					return (IntPtr)1;
				}
				bool flag = previewHandle != IntPtr.Zero && Native.GetForegroundWindow() == previewHandle;
				if (!Down(Keys.ControlKey) && !Down(Keys.Menu) && !Down(Keys.ShiftKey) && !Down(Keys.LWin) && !Down(Keys.RWin) && (flag || InFileList()))
				{
					swallowed = true;
					BeginInvoke((MethodInvoker)delegate
					{
						SpaceDown(time);
					});
					return (IntPtr)1;
				}
			}
		}
		return Native.CallNextHookEx(hook, code, wParam, lParam);
	}

	private void SpaceDown(int time)
	{
		openingPress = false;
		if (IsOpen)
		{
			preview.Close();
			return;
		}
		downAt = time;
		openingPress = true;
		string text = Selection.Get();
		if (text != null && (File.Exists(text) || Directory.Exists(text)))
		{
			Open(text);
		}
	}

	private void SpaceUp(int time)
	{
		if (openingPress && IsOpen && time - downAt >= 500)
		{
			preview.Close();
		}
		openingPress = false;
	}

	private void StartHook()
	{
		ManualResetEvent ready = new ManualResetEvent(false);
		hookThread = new Thread((ThreadStart)delegate
		{
			hookLoop = new ApplicationContext();
			hookMarshal = new Control();
			IntPtr handle = hookMarshal.Handle;
			hookProc = Hook;
			hook = Native.SetWindowsHookEx(13, hookProc, Native.GetModuleHandle(null), 0u);
			ready.Set();
			Application.Run(hookLoop);
			if (hook != IntPtr.Zero)
			{
				Native.UnhookWindowsHookEx(hook);
			}
			hook = IntPtr.Zero;
			hookMarshal.Dispose();
		});
		hookThread.IsBackground = true;
		hookThread.SetApartmentState(ApartmentState.STA);
		hookThread.Start();
		ready.WaitOne();
	}

	private void StopHook()
	{
		if (hookThread != null)
		{
			hookMarshal.BeginInvoke((MethodInvoker)delegate
			{
				hookLoop.ExitThread();
			});
			hookThread.Join(1000);
			hookThread = null;
			swallowed = false;
		}
	}

	private static int Current()
	{
		int hotkey = Settings.Hotkey;
		return (hotkey >= 0 && hotkey < HotkeyNames.Length) ? hotkey : 0;
	}

	private void Register()
	{
		int num = Current();
		Native.UnregisterHotKey(base.Handle, 1);
		StopHook();
		tray.Text = "Peek Lite (" + HotkeyNames[num] + ")";
		if (num == 0)
		{
			StartHook();
			if (hook == IntPtr.Zero)
			{
				tray.ShowBalloonTip(4000, "Peek Lite", "Space could not be set up. Pick another hotkey in the tray menu.", ToolTipIcon.Warning);
			}
		}
		else if (!Native.RegisterHotKey(base.Handle, 1, HotkeyMods[num] | 0x4000u, 32u))
		{
			tray.ShowBalloonTip(4000, "Peek Lite", HotkeyNames[num] + " is used by another app. Pick another in the tray menu.", ToolTipIcon.Warning);
		}
	}

	private void Toggle()
	{
		if (IsOpen)
		{
			preview.Close();
			return;
		}
		string text = Selection.Get();
		if (text != null && (File.Exists(text) || Directory.Exists(text)))
		{
			Open(text);
		}
	}

	public void Open(string file)
	{
		preview = new PreviewForm();
		preview.FormClosed += delegate
		{
			preview = null;
			previewHandle = IntPtr.Zero;
			BeginInvoke((MethodInvoker)delegate
			{
				GC.Collect();
				GC.WaitForPendingFinalizers();
				GC.Collect();
			});
		};
		preview.ShowFile(file);
		previewHandle = preview.Handle;
		preview.Show();
		preview.ComeToFront();
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 786)
		{
			Toggle();
		}
		base.WndProc(ref m);
	}
}
internal static class Program
{
	[STAThread]
	private static void Main(string[] args)
	{
		try
		{
			Native.SetProcessDPIAware();
		}
		catch (Exception)
		{
		}
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(false);
		if (args.Length > 0 && File.Exists(args[0]))
		{
			PreviewForm f = new PreviewForm();
			f.Shown += delegate
			{
				f.ShowFile(Path.GetFullPath(args[0]));
			};
			Application.Run(f);
			return;
		}
		bool createdNew;
		using (new Mutex(true, "PeekLite.SingleInstance", out createdNew))
		{
			if (createdNew)
			{
				TrayApp obj = new TrayApp();
				Application.Run();
				GC.KeepAlive(obj);
			}
		}
	}
}
