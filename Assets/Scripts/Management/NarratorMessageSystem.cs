using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public enum DeathCause { Unknown, Kroco, MidBoss, FinalBoss, DeadZone, FlyEnergyDepleted }
public static class NarratorMessageSystem
{
    private static int deaths, pauses;
    private static readonly Dictionary<string, string> last = new();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset() { deaths = pauses = 0; last.Clear(); }
    private static string Pick(string key, params string[] lines)
    {
        int i = Random.Range(0, lines.Length);
        if (lines.Length > 1 && last.TryGetValue(key, out string previous) && lines[i] == previous)
            i = (i + Random.Range(1, lines.Length)) % lines.Length;
        return last[key] = lines[i];
    }
    public static string Pause() => ++pauses % 5 == 0 ? "AT THIS POINT, PAUSING IS YOUR SPECIAL ABILITY." : Pick("pause", "THE EARTH ISN'T GOING TO RESTORE BY ITSELF.", "STRATEGIC RETREAT? SURE, LET'S CALL IT THAT.", "THE PLANTS CAN WAIT. PROBABLY?", "EVEN HEROES NEED A BREAK.", "THE APOCALYPSE CAN WAIT THOU.", "THE EARTH CALLED... IT WANTS ITS HERO BACK.", "SAVING THE WORLD IS EXHAUSTING. FAIR ENOUGH!");
    public static string Death(DeathCause cause)
    {
        deaths++;
        switch (deaths)
        {
            case 3: return "AHHH, HERE WE GO AGAIN.";
            case 25: return "AT THIS POINT, THE TIMELINE NEEDS THERAPY.";
            case 5: return "HOW MANY TIMES DOES OUR HERO NEED TO REGRESS?";
            case 10: return "RE:BIRTH? MORE LIKE RE:TRY.";
            case 15: return "IS THIS A RESTORATION GAME OR A REGRESSION SIMULATOR?";
            case 20: return "EVEN THE TIMELINE IS GETTING TIRED OF YOU.";
            case 50: return "YOUR DEDICATION IS IMPRESSIVE. YOUR SKILL ISN'T.";
            case 100: return "THE EARTH WILL BE RESTORED. EVENTUALLY, PROBABLY?";
        }
        switch (cause)
        {
            case DeathCause.Kroco: return Pick("kroco", "KROCO: 1. EARTH'S SAVIOR: 0.", "DEFEATED BY TRASH. LITERALLY.", "HOW DO YOU LOSE TO THE INTRO ENEMY?", 
                "KROCO DIDN'T EVEN NEED A BOSS HEALTH BAR.", "IMAGINE LOSING TO RECYCLABLE WASTE.", "KROCO SENDS HIS REGARDS. AND A REFUND.", "THE TRASH TOOK YOU OUT.", 
                "KROCO IS SUPPOSED TO BE WARM-UP, NOT YOUR GRAVE.", "THE EARTH NEEDS A HERO. NOT A TRASH CAN.", "KROCO IS A LEGEND. UNFORTUNATELY, NOT FOR THE RIGHT REASONS.", 
                "LOST TO KROCO. AT THIS POINT, WHO'S THE TRASH?");
            case DeathCause.MidBoss: return Pick("mid", "THAT WASN'T EVEN THE FINAL BOSS.", "MIDBOSS DIDN'T EVEN BREAK A SWEAT.", "MAYBE TRY DODGING NEXT TIME.", 
                "MIDBOSS? MORE LIKE YOUR FINAL BOSS.", "THE WARM-UP WAS APPARENTLY ENOUGH.", "MIDBOSS: 1, YOUR EGO: 0.", "BOSS MUSIC STARTED AND YOUR HEALTH BAR PANICKED.", 
                "MIDBOSS IS CALLED MID FOR A REASON N STILL TOO MUCH FOR YOU.", "EMOTIONAL DAMAGE HUH? EVEN THE PLANTS SAW THAT.");
            case DeathCause.FinalBoss: return Pick("boss", "THE BOSS HAS PHASES. YOU HAVE RETRIES.", "THE FINAL BOSS WAS, IN FACT, FINAL.", "THE WORLD CAN STILL BE SAVED. TRY AGAIN.", 
                "THE BOSS HAS PHASES. YOU HAVE EXCUSES.", "THAT HEALTH BAR WAS NOT A SUGGESTION.", "FINAL BOSS DIDN'T EVEN NEED A SECOND FORM.", "MENTALLY DESTROYED.");
            case DeathCause.DeadZone: return Pick("fall", "EVEN ICARUS HAD A REASON TO FALL. WHAT'S YOUR EXCUSE?", "ICARUS FLEW TOO CLOSE TO THE SUN. YOU JUST MISSED THE FLOOR.", 
                "GRAVITY REMAINS UNDEFEATED.", "THAT WAS NOT A SECRET PATH.", "THE FLOOR WAS OPTIONAL, APPARENTLY.", "THE EARTH NEEDS RESTORING, NOT EXCAVATING.", 
                "WRONG WAY. THE EARTH'S CORE IS NOT AN OBJECTIVE.", "THAT WAS A LEAP OF FAITH. MOSTLY A LEAP.", "SUBSCRIBED TO THE EXPRESS DROP TO THE BOTTOM.", "INTO THE VOID WE GO. AGAIN.", "DEEP DOWN INTO THE VOID...");
            case DeathCause.FlyEnergyDepleted: return Pick("fly", "0% ENERGY. 100% CONFIDENCE.", "THE ENERGY BAR WASN'T DECORATION.", "FLY ENERGY EMPTY. GRAVITY WINS AGAIN.", 
                "AERODYNAMICS HAS LEFT THE CHAT.", "FLIGHT PRIVILEGES REVOKED.", "EVEN ICARUS MANAGED TO STAY IN THE AIR LONGER.");
            default: return Pick("general", "SKILL ISSUE DETECTED.", "EVEN THE WEEDS LOOK DISAPPOINTED.", "THE EARTH DESERVES A SECOND ATTEMPT.", 
                "THE PLANET HAD HIGHER EXPECTATIONS.", "WATER GUN OUT, SKILL ISSUE IN.", "NOT EVERY REBIRTH STICKS THE LANDING.");
        }
    }
    public static string Victory() => SceneManager.GetActiveScene().name.ToLowerInvariant().Contains("city") ? Pick("city", "TRASH REMOVED. HERO STATUS PENDING.", "EVEN THE STREETS CAN BREATHE AGAIN.", 
        "THE STREETS ARE CLEANER THAN YOUR COMBAT RECORD.", "ONE CITY CLEANED. THE PLANET IS STILL WAITING.") : Pick("forest", "LIFE RETURNS. MIRACLES DO HAPPEN.", "THE FOREST SURVIVED YOU.", 
            "PLANTS REVIVED. EGO SLIGHTLY INFLATED.", "LOCAL PLANTS REPORT A MIRACULOUS RECOVERY.", "NATURE HEALS. YOUR AIM STILL NEEDS WORK.", "WATERED, CLEARED, AND STILL STANDING.");
}
