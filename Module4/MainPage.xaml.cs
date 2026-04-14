namespace Module4
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }
        string choice = "Male";

        private void TapMale_Tapped(object sender, TappedEventArgs e)
        {
            choice = "Male";
            FrameMale.BorderColor = Color.FromArgb("#0a0e29");
            FrameFemale.BorderColor = Color.FromArgb("#fdfdfd");
        }

        private void TapFemale_Tapped(object sender, TappedEventArgs e)
        {
            choice = "Female";
            FrameFemale.BorderColor = Color.FromArgb("#0a0e29");
            FrameMale.BorderColor = Color.FromArgb("#fdfdfd");
        }
        private void BtnCalculateBMI_Clicked(object sender, EventArgs e)
        {
            double height = double.Parse(LblHeight.Text);
            double weight = double.Parse(LblWeight.Text);
            double BMI = (weight * 703)/(height * height);
            string healthStatus = "";
            string recs = "";
            if (choice == "Male")
            {
                if (BMI < 18.5)
                {
                    healthStatus = "Underweight";
                    recs = "-Increase calorie intake with nutrient rich foods (e.g. nuts, lean protein, whole grains)" +
                        "\n-Incorporate strength training to build muscle mass. \n-Consult a nutritionist";
                }
                if ((18.5 <= BMI) && (BMI < 25)){
                    healthStatus = "Normal Weight";
                    recs = "-Maintain a balanced diet with proteins, healthy fats, and fiber." +
                        "\n-Stay physically active with at least 150 minutes of excercise per week."+
                        "\n-Keep regular check-ups to monitor overall health";
                }
                if ((25 <= BMI) && (BMI < 30))
                {
                    healthStatus = "Overweight";
                    recs = "-Reduce processed foods and focus on portion control. " +
                        "\n-Engage in regular aerobic excercises (e.g. jogging, swimming) and strength training" +
                        "\n-Drink plenty of water and track your progress";
                }
                else
                {
                    healthStatus = "Obese";
                    recs = "-Consult a doctor for personalized guidance. " +
                        "\n-Start with low-impact exercises (e.g. walking, cycling)" +
                        "\n-Follow a structured weight-loss meal plan and consider behavioral therapy for lifestyle changes." +
                        "\n-Avoid sugary drinks and maintain a consistent sleep schedule";
                }
            }
            else
            {
                if (BMI < 18)
                {
                    healthStatus = "Underweight";
                    recs = "-Increase calorie intake with nutrient rich foods (e.g. nuts, lean protein, whole grains)" +
                        "\n-Incorporate strength training to build muscle mass. \n-Consult a nutritionist";
                }
                if ((18 <= BMI) && (BMI < 24))
                {
                    healthStatus = "Normal Weight";
                    recs = "-Maintain a balanced diet with proteins, healthy fats, and fiber." +
                        "\n-Stay physically active with at least 150 minutes of excercise per week." +
                        "\n-Keep regular check-ups to monitor overall health";
                }
                if ((24 <= BMI) && (BMI < 29))
                {
                    healthStatus = "Overweight";
                    recs = "-Reduce processed foods and focus on portion control. " +
                        "\n-Engage in regular aerobic excercises (e.g. jogging, swimming) and strength training" +
                        "\n-Drink plenty of water and track your progress";
                }
                else
                {
                    healthStatus = "Obese";
                    recs = "-Consult a doctor for personalized guidance. " +
                        "\n-Start with low-impact exercises (e.g. walking, cycling)" +
                        "\n-Follow a structured weight-loss meal plan and consider behavioral therapy for lifestyle changes." +
                        "\n-Avoid sugary drinks and maintain a consistent sleep schedule";
                }

            }
            DisplayAlert("Your calculated BMI results are:", "Gender: " + choice +
                        "\nBMI: " + BMI.ToString() +
                        "\nHealth Status: " + healthStatus +
                        "\nRecommendations: \n" + recs
                        , "Ok");

        }
    }

}
