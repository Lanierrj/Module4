
namespace Module4;

public partial class DataPage : ContentPage
{
	double beemi;
	string status;
	string recs;

	public DataPage(double beemi, string status, string recs)
	{
		InitializeComponent();
		LblBMI.Text = "BMI: " + beemi.ToString();
		LblStatus.Text = "Status: " + status;
		this.beemi = beemi;
		this.status = status;
		this.recs = recs;

	}

    private void Button_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new RecsPage(recs));
    }
    private void Button_Clicked_1(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}