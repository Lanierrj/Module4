namespace Module4;

public partial class RecsPage : ContentPage
{
	string recs;
	public RecsPage(string recs)
	{
		InitializeComponent();
		LblRec.Text = recs;
		this.recs = recs;
	}
    private void Button_Clicked(object sender, EventArgs e)
    {
        Navigation.PopToRootAsync();
    }

    private void Button_Clicked_1(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}