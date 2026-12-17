/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
    Modified in 2026 by Dorennor for Dorennor's Leftovers Uninstaller (a fork): the Windows Update Agent API is late-bound (no WUApiLib COM
    reference, builds with dotnet build); same calls and behaviour.
*/

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

using Klocman;

namespace WinUpdateHelper
{
    internal static class UpdateManager
    {
        // WUApiLib.OperationResultCode
        private const int OrcNotStarted = 0;

        private const int OrcFailed = 4;
        private const int OrcAborted = 5;

        public static void UninstallUpdate(string updateId)
        {
            Console.WriteLine("Scanning updates...");
            var wuaSession = CreateComObject("Microsoft.Update.Session");
            var wuaSearcher = wuaSession.CreateUpdateSearcher();
            var wuaSearch =
                wuaSearcher.Search($"Type='Software' and IsInstalled=1 and UpdateID='{updateId}' and IsPresent=1");
            List<dynamic> updates = ToList(wuaSearch.Updates);
            if (updates.Count == 0)
                throw new ArgumentException("Selected update was not found");
            var uninstallable = updates.FindAll(x => (bool)x.IsUninstallable);
            if (uninstallable.Count == 0)
                throw new ArgumentException("Selected update is not uninstallable");

            var wuaInstaller = wuaSession.CreateUpdateInstaller();
            var collection = CreateComObject("Microsoft.Update.UpdateColl");
            foreach (var update in uninstallable)
                collection.Add(update);
            wuaInstaller.Updates = collection;

            Console.WriteLine("Uninstalling " + string.Join("; ", uninstallable.ConvertAll(x => (string)x.Title)) + "...");
            WaitForInstallerBusy(wuaInstaller);
            var result = wuaInstaller.Uninstall();
            WaitForInstallerBusy(wuaInstaller);

            switch ((int)result.ResultCode)
            {
                case OrcNotStarted:
                    throw new ArgumentException("Selected update is not uninstallable");
                case OrcFailed:
                    throw new COMException("Selected update is not uninstallable", (int)result.HResult);
                case OrcAborted:
                    throw new OperationCanceledException("Selected update is not uninstallable");
            }
            Console.WriteLine("Uninstall successful");
        }

        private static void WaitForInstallerBusy(dynamic wuaInstaller)
        {
            var count = 0;
            // Wait for some seconds
            while ((bool)wuaInstaller.IsBusy && count++ < 30) Thread.Sleep(250);
            if (count >= 20)
                throw new TimeoutException("Update installer is busy");
        }

        public static void WriteUpdateList()
        {
            var wuaSession = CreateComObject("Microsoft.Update.Session");
            var wuaSearcher = wuaSession.CreateUpdateSearcher();
            var wuaSearch = wuaSearcher.Search("IsInstalled=1 and IsPresent=1 and Type='Software'");
            List<dynamic> updates = ToList(wuaSearch.Updates);

            foreach (var update in updates)
            {
                var id = update.Identity;

                var result = HelperTools.KeyValueListToConsoleOutput(new List<KeyValuePair<string, object>>
                {
                    new("UpdateID", (object)id.UpdateID),
                    new("RevisionNumber", (object)id.RevisionNumber),

                    new("Title", (object)update.Title),
                    new("IsUninstallable", (object)update.IsUninstallable),

                    new("SupportUrl", (object)update.SupportUrl),

                    new("MinDownloadSize", (object)update.MinDownloadSize),
                    new("MaxDownloadSize", (object)update.MaxDownloadSize),
                    new("LastDeploymentChangeTime", (object)update.LastDeploymentChangeTime)
                });

                Console.WriteLine(result);
            }
        }

        private static dynamic CreateComObject(string progId)
        {
            return Activator.CreateInstance(Type.GetTypeFromProgID(progId, true));
        }

        private static List<dynamic> ToList(dynamic updateCollection)
        {
            var list = new List<dynamic>();
            int count = updateCollection.Count;
            for (var i = 0; i < count; i++)
                list.Add(updateCollection.Item(i));
            return list;
        }
    }
}