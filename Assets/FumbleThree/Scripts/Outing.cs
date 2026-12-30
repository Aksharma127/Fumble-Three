using System;
using UnityEngine;

namespace FumbleThree
{
    public enum Stage { Crew, Outbound, Charged, Spent, Result }

    // No input, physics, animation or persistence here. Only these transitions change ownership.
    public sealed class Outing
    {
        public Stage Phase { get; private set; }
        public bool HasGlobe => Phase == Stage.Charged || Phase == Stage.Spent;
        public bool BridgeUp => Phase != Stage.Charged;
        public bool InPlay => Phase != Stage.Crew && Phase != Stage.Result;
        public bool Refilled { get; private set; }
        public bool Recharge()
        {
            if(Phase!=Stage.Spent||Refilled) return false;
            Refilled=true;
            Phase=Stage.Charged;
            return true;
        }
        public bool KeptCharge { get; private set; }
        public bool Departed { get; private set; }
        public int Falls { get; private set; }
        public float Seconds { get; private set; }

        public void Start()
        {
            Phase = Stage.Outbound;
            Departed = KeptCharge = Refilled = false;
            Seconds = 0;
            Falls = 0;
        }

        public void Choose() => Phase = Stage.Crew;
        public void Advance(float dt, bool moving)
        {
            if (!InPlay) return;
            Departed |= moving;
            if (Departed) Seconds += Mathf.Max(0, dt);
        }
        public bool Borrow()
        {
            if (Phase != Stage.Outbound) return false;
            Phase = Stage.Charged;
            Departed = true;
            return true;
        }
        public bool Spend()
        {
            if (Phase != Stage.Charged) return false;
            Phase = Stage.Spent;
            return true;
        }
        public void Fall()
        {
            if (!InPlay) return;
            Seconds += 3f;
            Falls++;
        }
        public bool Deliver()
        {
            if (!HasGlobe) return false;
            KeptCharge = Phase == Stage.Charged;
            Phase = Stage.Result;
            return true;
        }
        public static string TimeLabel(float seconds)
        {
            if (seconds <= 0) return "--:--.--";
            int cs = Mathf.FloorToInt(seconds * 100);
            return $"{cs / 6000:00}:{cs / 100 % 60:00}.{cs % 100:00}";
        }
    }

    public sealed class BellwaterRecords
    {
        const string NormalKey = "FumbleThree.Bellwater.1.";
        string Prefix = NormalKey;
#if UNITY_EDITOR || BELLWATER_TEST
        public void UseTestSlot(string slot)
        {
            Prefix=NormalKey+"test."+slot+".";
            Read();
        }
        public void ClearTestSlot()
        {
            if(Prefix==NormalKey) return;
            PlayerPrefs.DeleteKey(Prefix+"intact");
            PlayerPrefs.DeleteKey(Prefix+"spent");
            PlayerPrefs.DeleteKey(Prefix+"recovered");
            PlayerPrefs.Save();
            Prefix=NormalKey;
            Read();
        }
#endif
        public float Intact { get; private set; }
        public float Spent { get; private set; }
        public bool Powered => Intact > 0 || Recovered;
        public bool Recovered {get;private set;}
        public bool Repaired => Powered || Spent > 0;

        public void Read()
        {
            Recovered=PlayerPrefs.GetInt(Prefix+"recovered")==1;
            Intact = PlayerPrefs.GetFloat(Prefix + "intact");
            Spent = PlayerPrefs.GetFloat(Prefix + "spent");
        }
        public bool Bank(Outing game)
        {
            if (game.Phase != Stage.Result || game.Seconds <= 0) return false;
            if(game.Refilled)
            {
                if(game.KeptCharge) {Recovered=true; PlayerPrefs.SetInt(Prefix+"recovered",1); PlayerPrefs.Save();}
                return false;
            }
            float best = game.KeptCharge ? Intact : Spent;
            if (best > 0 && best <= game.Seconds) return false;
            PlayerPrefs.SetFloat(Prefix + (game.KeptCharge ? "intact" : "spent"), game.Seconds);
            PlayerPrefs.Save();
            Read();
            return true;
        }
    }
}
