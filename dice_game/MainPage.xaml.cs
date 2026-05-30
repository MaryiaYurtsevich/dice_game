using System.Collections.Generic;

namespace dice_game;
public partial class MainPage : ContentPage
{
    private Random random = new Random();

    private int gameScore = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    private void RollButton_Clicked(object sender, EventArgs e)
    {
        int[] dice = new int[5];

        for (int i = 0; i < 5; i++)
        {
            dice[i] = random.Next(1, 7);
        }

        Dice1.Source = $"k{dice[0]}.jpg";
        Dice2.Source = $"k{dice[1]}.jpg";
        Dice3.Source = $"k{dice[2]}.jpg";
        Dice4.Source = $"k{dice[3]}.jpg";
        Dice5.Source = $"k{dice[4]}.jpg";

        int roundScore = CalculatePoints(dice);

        RoundResultLabel.Text = roundScore.ToString();

        gameScore += roundScore;

        GameResultLabel.Text = gameScore.ToString();
    }

    private void ResetButton_Clicked(object sender, EventArgs e)
    {
        Dice1.Source = "question.jpg";
        Dice2.Source = "question.jpg";
        Dice3.Source = "question.jpg";
        Dice4.Source = "question.jpg";
        Dice5.Source = "question.jpg";

        gameScore = 0;

        RoundResultLabel.Text = "0";
        GameResultLabel.Text = "0";
    }

    private int CalculatePoints(int[] dice)
    {
        int score = 0;

        Dictionary<int, int> counts = new Dictionary<int, int>();

        for (int i = 1; i <= 6; i++)
        {
            counts[i] = 0;
        }

        foreach (int value in dice)
        {
            counts[value]++;
        }

        foreach (int value in dice)
        {
            if (counts[value] >= 2)
            {
                score += value;
            }
        }

        return score;
    }
}