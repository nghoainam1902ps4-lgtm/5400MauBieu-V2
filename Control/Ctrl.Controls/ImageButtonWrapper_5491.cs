using Controls.Interfaces;
using Sunny.UI;

public class ImageButtonWrapper_5491 : IApcControl
{
    private readonly UIImageButton _imageButton;

    public ImageButtonWrapper_5491(UIImageButton imageButton)
    {
        _imageButton = imageButton;
    }

    public string Text
    {
        get => _imageButton.Text;
        set => _imageButton.Text = value;
    }

    public string Label
    {
        get => _imageButton.Text; // Có thể thay đổi theo cách bạn cần
        set => _imageButton.Text = value; // Cập nhật nhãn
    }

    // Có thể thêm các thuộc tính hoặc phương thức khác nếu cần
}