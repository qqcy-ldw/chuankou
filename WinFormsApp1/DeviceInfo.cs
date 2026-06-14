using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp1;

public class DeviceInfo : EventArgs
{
    public string Name { get; set; }

    private int _age;
    public int age
    {
        get
        {
            return _age;
        }
        set
        {
            if (value < 18)
            {
                MessageBox.Show("不能小于18");
            }
            else 
            {
                _age = value;
            }
        }
    }

    public DeviceInfo(string Name, int age)
    {
        this.Name = Name;
        this.age = age;
    }

    public string DisplayText
    {
        get
        {
            return $"{Name} - {_age}岁";
        }
    }
}