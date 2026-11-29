using RailroaderModSettings;

namespace tostilities;

public sealed class Settings
{
	// Client-sided tweaks. These always work and only apply to you.
	private const string client_side = "Client-sided tweaks";
	
	[ModSetting("Enable bunny hopping (hold space to keep jumping)", Section = client_side)]
	public bool EnableBunnyHopping = false;
	
	[ModSetting("Show real-life time instead of in-game time on messages in the console", Section = client_side)]
	public bool ConsoleStampsRealTime = true;
	
	[ModSetting("Make it possible to add any rolling stock you own to a crew", Section = client_side)]
	public bool CrewDinges = true;
	
	
	// Server-sided tweaks. These only work in multiplayer if you are the server host, and apply to ALL players
	private const string server_side = "Server-sided tweaks";
	
	// Pushing
	
	[ModSetting("Car push force multiplier. Higher number → bigger YEET.", Section = server_side)]
	public int PushForceMultiplier = 1;
	
	[ModSetting("By default, the speed of pushed cars is limited to 3 mph and the distance to 5 m. This tweak removes those limitations.", Section = server_side)]
	public bool DisablePushSpeedDistanceLimiter = false;
	
	// Damage
	
	[ModSetting("Disable derailing", Section = server_side)]
	public bool DisableDerailing = false;
	
	[ModSetting("Disable damage to rolling stock", Section = server_side)]
	public bool DisableDamage = false;
	
	[ModSetting("Report damage to rolling stock and derailments in the console", Section = server_side)]
	public bool ReportDamage = true;
	
	// Messages
	
	[ModSetting("Show a customizable message in the console when a new player joins", Section = server_side)]
	public bool EnableWelcomeMessage = false;
	
	
	public const string playername_replaceo = "<playername>";
	
	[ModSetting($"Welcome message text. ‹playername› will be replaced with the name of the player.", Section = server_side)]
	public string WelcomeMessage = $"{playername_replaceo}, welcome to the server!";
	
	// todo When many cars get delivered at once, show only 1 payment message in the console"
	// public bool MergePaymentMessages = false;
	
	// Logging
	private const string logging = "Logging stuff";
	
	[ModSetting("Log messages to the in-game console as well as Player.log", Section = logging)]
	public bool LogToConsole = false;
	[ModSetting("Enable debug messages", Section = logging)]
	public bool EnableDebugLogs = false;

	public void OnChanged()
	{
		PushForceMultiplier = Clamp(PushForceMultiplier, 0, 1000);
	}

	private static int Clamp(int value, int min, int max) 
	{
		if (value < min) return min;
		if (value > max) return max;
		return value;
	}
}