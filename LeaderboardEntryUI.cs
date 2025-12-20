using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LeaderboardEntryUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI rankText;
    public TextMeshProUGUI playerNameText;
    public TextMeshProUGUI goldText;
    public Image backgroundImage;

    [Header("Colors")]
    public Color firstPlaceColor = new Color(1f, 0.84f, 0f, 0.2f); // Gold tint
    public Color secondPlaceColor = new Color(0.75f, 0.75f, 0.75f, 0.2f); // Silver tint
    public Color thirdPlaceColor = new Color(0.8f, 0.5f, 0.2f, 0.2f); // Bronze tint
    public Color currentPlayerColor = new Color(0.73f, 0.53f, 0.99f, 0.3f); // Purple tint
    public Color normalColor = new Color(0.1f, 0.1f, 0.1f, 0.5f);

    public void Setup(LeaderboardEntry entry)
    {
        // Set rank with suffix
        rankText.text = GetRankWithSuffix(entry.rank);

        // Set player name (highlight if current player)
        playerNameText.text = entry.playerName;
        if (entry.isCurrentPlayer)
        {
            playerNameText.color = ColorPalette.Primary;
            playerNameText.fontStyle = FontStyles.Bold;
        }

        // Format gold amount
        goldText.text = FormatGold(entry.gold);

        // Set background color based on rank
        SetBackgroundColor(entry.rank, entry.isCurrentPlayer);
    }

    string GetRankWithSuffix(int rank)
    {
        if (rank == 1) return "1st";
        if (rank == 2) return "2nd";
        if (rank == 3) return "3rd";
        return $"{rank}th";
    }

    string FormatGold(int gold)
    {
        if (gold >= 1000000) return $"${gold / 1000000f:F1}M";
        if (gold >= 1000) return $"${gold / 1000f:F1}K";
        return $"${gold:N0}";
    }

    void SetBackgroundColor(int rank, bool isCurrentPlayer)
    {
        if (isCurrentPlayer)
        {
            backgroundImage.color = currentPlayerColor;
        }
        else
        {
            switch (rank)
            {
                case 1:
                    backgroundImage.color = firstPlaceColor;
                    rankText.color = Color.yellow;
                    break;
                case 2:
                    backgroundImage.color = secondPlaceColor;
                    rankText.color = Color.gray;
                    break;
                case 3:
                    backgroundImage.color = thirdPlaceColor;
                    rankText.color = new Color(0.8f, 0.5f, 0.2f); // Bronze
                    break;
                default:
                    backgroundImage.color = normalColor;
                    rankText.color = ColorPalette.TextSecondary;
                    break;
            }
        }
    }
}
