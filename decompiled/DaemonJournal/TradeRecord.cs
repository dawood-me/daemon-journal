using System;

namespace DaemonJournal;

public sealed class TradeRecord
{
	public long Id { get; set; }

	public string Symbol { get; set; } = "XAUUSD";

	public string Direction { get; set; } = "Buy";

	public string State { get; set; } = "Planned";

	public string Account { get; set; } = "Live";

	public string Strategy { get; set; } = "";

	public string Session { get; set; } = "London";

	public string Grade { get; set; } = "C";

	public double Entry { get; set; }

	public double Stop { get; set; }

	public double Target { get; set; }

	public double Exit { get; set; }

	public double Lots { get; set; }

	public double RiskPercent { get; set; } = 1.0;

	public double Spread { get; set; }

	public double Swap { get; set; }

	public double Commission { get; set; }

	public double Pnl { get; set; }

	public double Mood { get; set; } = 3.0;

	public double Confidence { get; set; } = 3.0;

	public double Sleep { get; set; } = 3.0;

	public double Stress { get; set; } = 2.0;

	public bool FollowedRules { get; set; } = true;

	public string Emotion { get; set; } = "Calm";

	public string Mistakes { get; set; } = "";

	public string NotesRtf { get; set; } = "";

	public int Checklist { get; set; }

	public DateTime Opened { get; set; } = DateTime.Now;

	public DateTime? Closed { get; set; }
}
