using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Threading; // Add this line
using System.Windows.Markup;
using Update.Models;

namespace Update;

public partial class MainWindow : Window, IComponentConnector
{
    private DispatcherTimer _timer; // Change Timer to DispatcherTimer

    public string FileUpdate { get; set; }

    public MainWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        _timer = new DispatcherTimer // Change Timer to DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1) // Change Interval to TimeSpan
        };
        _timer.Tick += _timer_Tick;
        _timer.Start();
    }

    private void _timer_Tick(object sender, EventArgs e)
    {
        //Process[] processesByName = Process.GetProcessesByName("APC");
        Process[] processesByName = Process.GetProcessesByName("5491MauBieu");
        if (processesByName.Length != 0 && processesByName.Where((Process q) => q.MainModule?.FileVersionInfo?.ProductName == "5491 - Profile").FirstOrDefault() != null)
        {
            return;
        }
        _timer.Stop();
        try
        {
            BackgroundWorker _worker = new BackgroundWorker
            {
                WorkerReportsProgress = true
            };
            _worker.DoWork += delegate (object loadingSender, DoWorkEventArgs eLoading)
            {
                UpdateResultModel updateResultModel = new UpdateResultModel();
                FileInfo fileInfo = new FileInfo(FileUpdate);
                if (fileInfo.Exists)
                {
                    _worker.ReportProgress(0, "Đang lấy dữ liệu update từ file...");
                    List<UpdateActionModel> list = new List<UpdateActionModel>();
                    using (StreamReader streamReader = new StreamReader(fileInfo.FullName))
                    {
                        string text = streamReader.ReadToEnd();
                        if (!string.IsNullOrEmpty(text))
                        {
                            string[] array = text.Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                            for (int i = 0; i < array.Length; i++)
                            {
                                string[] array2 = array[i].Split('|');
                                list.Add(new UpdateActionModel
                                {
                                    Value1 = array2[2],
                                    Value2 = array2[3],
                                    Order = int.Parse(array2[0]),
                                    Action = int.Parse(array2[1])
                                });
                            }
                        }
                    }
                        foreach (UpdateActionModel item in list.OrderBy((UpdateActionModel m) => m.Order))
                    {
                        string fileName = Path.GetFileName(item.Value1);
                        if (!(fileName == "Update.exe"))
                        {
                            if (item.Action == 0)
                            {
                                _worker.ReportProgress(0, "Đang sao chép dữ liệu: " + fileName);
                                if (File.Exists(item.Value1))
                                {
                                        // Đảm bảo thư mục đích tồn tại trước khi sao chép
                                        string destDir = Path.GetDirectoryName(item.Value2);
                                        if (!string.IsNullOrEmpty(destDir) && !Directory.Exists(destDir))
                                        {
                                            Directory.CreateDirectory(destDir);
                                        }
                                    File.Copy(item.Value1, item.Value2, overwrite: true);
                                }
                            }
                            else if (item.Action == 1)
                            {
                                File.Delete(item.Value1);
                            }
                        }
                    }
                    updateResultModel.IsSuccess = true;
                }
                else
                {
                    updateResultModel.IsSuccess = false;
                    updateResultModel.Message = "Không tìm thấy file thông tin update" + Environment.NewLine + FileUpdate;
                }
                eLoading.Result = updateResultModel;
            };
            _worker.ProgressChanged += delegate (object loadingSender, ProgressChangedEventArgs eLoading)
            {
                if (eLoading != null && eLoading.UserState != null)
                {
                    _lb_report.Content = eLoading.UserState.ToString();
                }
            };
            _worker.RunWorkerCompleted += delegate (object loadingSender, RunWorkerCompletedEventArgs eLoading)
            {
                try
                {
                    if (eLoading.Error != null)
                    {
                        System.Windows.MessageBox.Show("Lỗi: " + eLoading.Error, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
                    }
                    else
                    {
                        UpdateResultModel updateResultModel2 = eLoading.Result as UpdateResultModel;
                        _lb_report.Content = null;
                        if (updateResultModel2.IsSuccess)
                        {
                            string path = AppDomain.CurrentDomain.BaseDirectory + "\\Log\\UpdateLog.txt";
                            System.Windows.MessageBox.Show("Cập nhật thành công!");
                            File.WriteAllText(path, string.Empty);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show(updateResultModel2.Message);
                        }
                        if (File.Exists("5491MauBieu.exe"))
                        {
                            Process.Start("5491MauBieu.exe", "-update");
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Không tìm thấy 5491MauBieu.exe");
                        }
                        System.Windows.Application.Current.Shutdown();
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
                }
            };
            _worker.RunWorkerAsync();
        }
        catch (Exception ex2)
        {
            System.Windows.MessageBox.Show(ex2.Message);
        }
    }
}