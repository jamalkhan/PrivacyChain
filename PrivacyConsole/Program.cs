using Libplanet;
using Libplanet.Action;
using Libplanet.Blockchain;
using Libplanet.Blockchain.Policies;
using Libplanet.Crypto;
using Libplanet.Store;
using Libplanet.Store.Trie;
using Libplanet.RocksDBStore;
using System;
using System.Collections.Generic;


Console.WriteLine("Hello, World!");

/ Step 1: Initialize blockchain
var privateKey = new PrivateKey();
var genesisBlock = BlockChain<PolymorphicAction<IAction>>.MakeGenesisBlock(
    privateKey: privateKey,
    actions: new PolymorphicAction<IAction>[] { }
    );

var storePath = "./blockchain-data";
using var store = new RocksDBStore(storePath);
var policy = new BlockPolicy<PolymorphicAction<IAction>>();
var blockchain = new BlockChain<PolymorphicAction<IAction>>(policy, store, genesisBlock);

// Step 2: Create and execute a set preference transaction
var userId = "user123";
var preferences = new Dictionary<string, bool>
{
    { "email_optin", true },
    { "cookie_consent", true },
    { "notifications", false }
};
var setAction = new SetPreferenceAction { UserId = userId, Preferences = preferences };
var tx = blockchain.MakeTransaction(privateKey, new PolymorphicAction<IAction>[] { setAction });
blockchain.MineBlock(privateKey); // Mine to include transaction

// Step 3: Query preferences
var state = blockchain.GetState(new Address(privateKey.PublicKey).ToByteArray().Concat(System.Text.Encoding.UTF8.GetBytes(userId)));
if (state is Dictionary dict)
{
    var prefDict = (Dictionary)dict["preferences"];
    Console.WriteLine($"Preferences for {userId}:");
    foreach (var kvp in prefDict)
    {
        var key = (Text)kvp.Key;
        var value = BitConverter.ToBoolean(((Binary)kvp.Value).ToByteArray(), 0);
        Console.WriteLine($"{key}: {value}");
    }
}
