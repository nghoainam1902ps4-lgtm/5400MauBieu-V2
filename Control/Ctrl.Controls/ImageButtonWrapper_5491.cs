using Controls.Controls;
using Controls.Interfaces;
using Models.ResourceFiles.Core;
using Sunny.UI;

public class ImageButtonWrapper_5491 : IApcControl
{
    private readonly UIImageButton _imageButton;

    public ImageButtonWrapper_5491(UIImageButton imageButton)
    {
        _imageButton = imageButton;
    }

    /// <summary>Key icon menu: giữ ở Tag, Text của nút chỉ để hiển thị (xem <see cref="MenuIconButtonExtensions"/>).</summary>
    public string Text
    {
        get => _imageButton.GetMenuIconKey();
        set
        {
            _imageButton.Tag = value;
            _imageButton.Text = MenuIconStore.DisplayName(value);
        }
    }

    public string Label
    {
        get => _imageButton.Text; // Có thể thay đổi theo cách bạn cần
        set => _imageButton.Text = value; // Cập nhật nhãn
    }

    // Có thể thêm các thuộc tính hoặc phương thức khác nếu cần
}
