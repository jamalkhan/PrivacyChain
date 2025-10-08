using Libplanet.Action;
using Libplanet.Crypto;
using Bencodex.Types;
using System;
using System.Collections.Generic;

namespace ConsentChain
{
    [ActionType("set_preference")]
    public class SetPreferenceAction : IAction
    {
        public string UserId { get; set; }
        public Dictionary<string, bool> Preferences { get; set; } // e.g., {"email_optin": true, "cookie_consent": false}

        public IValue PlainValue => 
            Dictionary.Empty
                .Add("user_id", UserId)
                .Add("preferences", new Dictionary(
                    Preferences.Select(kvp => KeyValuePair.Create((Text)kvp.Key, (IValue)(Binary)BitConverter.GetBytes(kvp.Value))));

        public void LoadPlainValue(IValue plainValue)
        {
            var dict = (Dictionary)plainValue;
            UserId = (Text)dict["user_id"];
            Preferences = new Dictionary<string, bool>();
            var prefDict = (Dictionary)dict["preferences"];
            foreach (var kvp in prefDict)
            {
                Preferences.Add((string)(Text)kvp.Key, BitConverter.ToBoolean(((Binary)kvp.Value).ToByteArray(), 0));
            }
        }

        public IAccountStateDelta Execute(IActionContext context)
        {
            var state = context.PreviousStates;
            var key = new Address(context.Signer).ToByteArray().Concat(System.Text.Encoding.UTF8.GetBytes(UserId));
            return state.SetState(key, PlainValue);
        }
    }

    [ActionType("get_preference")]
    public class GetPreferenceAction : IAction
    {
        public string UserId { get; set; }

        public IValue PlainValue => Dictionary.Empty.Add("user_id", UserId);

        public void LoadPlainValue(IValue plainValue)
        {
            UserId = (Text)((Dictionary)plainValue)["user_id"];
        }

        public IAccountStateDelta Execute(IActionContext context)
        {
            // Read-only action; no state change
            return context.PreviousStates;
        }
    }
}