#if DEBUG
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using UnityEngine;
using YellowTaxiAP.Managers;
using Object = UnityEngine.Object;

namespace YellowTaxiAP
{
    public static class DebugLocationHelper
    {
        public static bool Enabled { get; set; }
        public static bool ExtraZoneInfo => false;
        public static bool ExtraClipboardInfo => false;

        #region Hub

        [Description("Granny's Island - Starting Area")]
        public static Dictionary<string, string> GrannysIslandStart = new()
        {
            { "0_03_00037", "Granny's Island - Coin in Starting Area #1" },
            { "0_03_00038", "Granny's Island - Coin in Starting Area #2" },
            { "0_03_00086", "Granny's Island - Coin in Starting Area #3" },
            { "0_03_00098", "Granny's Island - Coin in Starting Area #4" },
            { "0_03_00117", "Granny's Island - Coin in Starting Area #5" },
            { "0_03_00149", "Granny's Island - Coin in Starting Area #6" },
        };

        [Description("Granny's Island Hat World")]
        public static Dictionary<string, string> HubHatWorld = new()
        {
            { "0_07_00002", "Purchase Top Hat" },
            { "0_07_00001", "Purchase Propeller Cap" },
            { "0_07_00000", "Purchase No Hat" },
            { "0_07_00003", "Purchase Morio Hat" },
            { "0_07_00004", "Purchase Taxi Stack Hat" },
        };

        [Description("Granny's Island - Moat")]
        public static Dictionary<string, string> GrannysIslandMoat = new()
        {
            { "0_03_00151", "Granny's Island - Coin in Moat #1" },
            { "0_03_00100", "Granny's Island - Coin in Moat #2" },
            { "0_03_00088", "Granny's Island - Coin in Moat #3" },
            { "0_03_00040", "Granny's Island - Coin in Moat #4" },
            { "0_03_00021", "Granny's Island - Coin in Moat #5" },
            { "0_03_00023", "Granny's Island - Coin in Moat #6" },
            { "0_03_00025", "Granny's Island - Coin in Moat #7" },
            { "0_03_00027", "Granny's Island - Coin in Moat #8" },
            { "0_03_00029", "Granny's Island - Coin in Moat #9" },
            { "0_03_00031", "Granny's Island - Coin in Moat #10" },
            { "0_03_00036", "Granny's Island - Coin in Moat #11" },
            { "0_03_00035", "Granny's Island - Coin in Moat #12" },
            { "0_03_00034", "Granny's Island - Coin in Moat #13" },
            { "0_03_00033", "Granny's Island - Coin in Moat #14" },
            { "0_03_00032", "Granny's Island - Coin in Moat #15" },
            { "0_03_00030", "Granny's Island - Coin in Moat #16" },
            { "0_03_00028", "Granny's Island - Coin in Moat #17" },
            { "0_03_00026", "Granny's Island - Coin in Moat #18" },
            { "0_03_00024", "Granny's Island - Coin in Moat #19" },
            { "0_03_00022", "Granny's Island - Coin in Moat #20" },
            { "0_03_00020", "Granny's Island - Coin in Moat #21" },
            { "0_03_00039", "Granny's Island - Coin in Moat #22" },
            { "0_03_00087", "Granny's Island - Coin in Moat #23" },
            { "0_03_00099", "Granny's Island - Coin in Moat #24" },
            { "0_03_00150", "Granny's Island - Coin in Moat #25" },
            { "0_21_00004", "Granny's Island - Cheese in Moat" },
        };

        [Description("Granny's Island - Main Area")]
        public static Dictionary<string, string> GrannysIslandMain = new()
        {
            // Granny's Island - Main Area
            { "0_03_00153", "Granny's Island - Coin Bag on Road #1" },
            { "0_03_00384", "Granny's Island - Coin Bag on Road #2" },
            { "0_03_00154", "Granny's Island - Coin on Road #1" },
            { "0_03_00156", "Granny's Island - Coin on Road #2" },
            { "0_03_00157", "Granny's Island - Coin on Road #3" },
            { "0_03_00158", "Granny's Island - Coin on Road #4" },
            { "0_03_00159", "Granny's Island - Coin on Road #5" },
            { "0_03_00165", "Granny's Island - Coin on Road #6" },
            { "0_03_00164", "Granny's Island - Coin on Road #7" },
            { "0_03_00163", "Granny's Island - Coin on Road #8" },
            { "0_03_00162", "Granny's Island - Coin on Road #9" },
            { "0_03_00161", "Granny's Island - Coin on Road #10" },
            { "0_03_00166", "Granny's Island - Coin on Road #11" },
            { "0_03_00167", "Granny's Island - Coin on Road #12" },
            { "0_03_00168", "Granny's Island - Coin on Road #13" },
            { "0_03_00169", "Granny's Island - Coin on Road #14" },
            { "0_03_00170", "Granny's Island - Coin on Road #15" },
            { "0_03_00172", "Granny's Island - Coin on Road #16" },
            { "0_03_00173", "Granny's Island - Coin on Road #17" },
            { "0_03_00174", "Granny's Island - Coin on Road #18" },
            { "0_03_00175", "Granny's Island - Coin on Road #19" },
            { "0_03_00176", "Granny's Island - Coin on Road #20" },
            { "0_03_00177", "Granny's Island - Coin on Road #21" },
            { "0_03_00178", "Granny's Island - Coin on Road #22" },
            { "0_03_00391", "Granny's Island - Coin on Road #23" },
            { "0_03_00390", "Granny's Island - Coin on Road #24" },
            { "0_03_00389", "Granny's Island - Coin on Road #25" },
            { "0_03_00388", "Granny's Island - Coin on Road #26" },
            { "0_03_00387", "Granny's Island - Coin on Road #27" },
            { "0_03_00386", "Granny's Island - Coin on Road #28" },
            { "0_03_00385", "Granny's Island - Coin on Road #29" },
            { "0_03_00597", "Granny's Island - Coin on Mountain Road #1" },
            { "0_03_00598", "Granny's Island - Coin on Mountain Road #2" },
            { "0_03_00611", "Granny's Island - Coin on Mountain Road #3" },
            { "0_03_00613", "Granny's Island - Coin on Mountain Road #4" },
            { "0_03_00630", "Granny's Island - Coin on Mountain Road #5" },
            { "0_09_00300", "Granny's Island - Checkpoint on Road" },
            { "0_21_00002", "Granny's Island - Cheese Near Tonzi Patonzi" },
            { "0_03_00241", "Granny's Island - Coin in UFO Crash Site #1" },
            { "0_03_00239", "Granny's Island - Coin in UFO Crash Site #2" },
            { "0_03_00237", "Granny's Island - Coin in UFO Crash Site #3" },
            { "0_03_00234", "Granny's Island - Coin in UFO Crash Site #4" },
            { "0_03_00232", "Granny's Island - Coin in UFO Crash Site #5" },
            { "0_03_00230", "Granny's Island - Coin in UFO Crash Site #6" },
            { "0_03_00228", "Granny's Island - Coin in UFO Crash Site #7" },
            { "0_03_00227", "Granny's Island - Coin in UFO Crash Site #8" },
            { "0_03_00226", "Granny's Island - Coin in UFO Crash Site #9" },
            { "0_03_00225", "Granny's Island - Coin in UFO Crash Site #10" },
            { "0_03_00224", "Granny's Island - Coin in UFO Crash Site #11" },
            { "0_03_00229", "Granny's Island - Coin in UFO Crash Site #12" },
            { "0_03_00231", "Granny's Island - Coin in UFO Crash Site #13" },
            { "0_03_00233", "Granny's Island - Coin in UFO Crash Site #14" },
            { "0_03_00235", "Granny's Island - Coin in UFO Crash Site #15" },
            { "0_03_00238", "Granny's Island - Coin in UFO Crash Site #16" },
            { "0_03_00240", "Granny's Island - Coin in UFO Crash Site #17" },
            { "0_03_00242", "Granny's Island - Coin in UFO Crash Site #18" },
            { "0_03_00244", "Granny's Island - Coin in UFO Crash Site #19" },
            { "0_03_00245", "Granny's Island - Coin in UFO Crash Site #20" },
            { "0_03_00246", "Granny's Island - Coin in UFO Crash Site #21" },
            { "0_03_00247", "Granny's Island - Coin in UFO Crash Site #22" },
            { "0_03_00248", "Granny's Island - Coin in UFO Crash Site #23" },
            { "0_03_00243", "Granny's Island - Coin in UFO Crash Site #24" },
            { "0_03_00236", "Granny's Island - Chest in UFO Crash Site" },
            { "0_21_00005", "Granny's Island - Cheese in Construction Site" },
            { "0_21_00006", "Granny's Island - Cheese Near Construction Site" },
            { "0_21_00000", "Granny's Island - Cheese Behind City" },
            { "0_03_00185", "Granny's Island - Coin Behind City #1" },
            { "0_03_00184", "Granny's Island - Coin Behind City #2" },
            { "0_03_00183", "Granny's Island - Coin Behind City #3" },
            { "0_03_00181", "Granny's Island - Coin Behind City #4" },
            { "0_03_00180", "Granny's Island - Coin Behind City #5" },
            { "0_03_00179", "Granny's Island - Coin Behind City #6" },
            { "0_03_00182", "Granny's Island - Coin Bag Behind City" },
            { "0_03_00271", "Granny's Island - Coin Bag on Fenced City Cliff #1" },
            { "0_03_00272", "Granny's Island - Coin Bag on Fenced City Cliff #2" },
            { "0_03_00269", "Granny's Island - Coin Near Oil Pump #1" },
            { "0_03_00299", "Granny's Island - Coin Near Oil Pump #2" },
            { "0_03_00310", "Granny's Island - Coin Near Oil Pump #3" },
            { "0_03_00317", "Granny's Island - Coin Near Oil Pump #4" },
            { "0_03_00379", "Granny's Island - Coin Near Oil Pump #5" },
            { "0_03_00160", "Granny's Island - Chest by Poop House" },
            { "0_03_00018", "Granny's Island - Coin in Underwater Maze #1" },
            { "0_03_00013", "Granny's Island - Coin in Underwater Maze #2" },
            { "0_03_00011", "Granny's Island - Coin in Underwater Maze #3" },
            { "0_03_00009", "Granny's Island - Coin in Underwater Maze #4" },
            { "0_03_00007", "Granny's Island - Coin in Underwater Maze #5" },
            { "0_03_00006", "Granny's Island - Coin in Underwater Maze #6" },
            { "0_03_00004", "Granny's Island - Coin in Underwater Maze #7" },
            { "0_03_00003", "Granny's Island - Coin in Underwater Maze #8" },
            { "0_03_00002", "Granny's Island - Coin in Underwater Maze #9" },
            { "0_03_00001", "Granny's Island - Coin in Underwater Maze #10" },
            { "0_03_00005", "Granny's Island - Coin in Underwater Maze #11" },
            { "0_03_00008", "Granny's Island - Coin in Underwater Maze #12" },
            { "0_03_00010", "Granny's Island - Coin in Underwater Maze #13" },
            { "0_03_00012", "Granny's Island - Coin in Underwater Maze #14" },
            { "0_03_00014", "Granny's Island - Coin in Underwater Maze #15" },
            { "0_03_00015", "Granny's Island - Coin in Underwater Maze #16" },
            { "0_03_00016", "Granny's Island - Coin in Underwater Maze #17" },
            { "0_03_00017", "Granny's Island - Coin in Underwater Maze #18" },
            { "0_01_00013", "Granny's Island - Gear - Underwater Maze" },
            { "0_03_00045", "Granny's Island - Coin on Pier #1" },
            { "0_03_00046", "Granny's Island - Coin on Pier #2" },
            { "0_03_00047", "Granny's Island - Coin on Pier #3" },
            { "0_03_00048", "Granny's Island - Coin on Pier #4" },
            { "0_03_00049", "Granny's Island - Coin on Pier #5" },
            { "0_09_00640", "Granny's Island - Checkpoint on Pier" },
            { "0_21_00003", "Granny's Island - Cheese on Pier" },
            { "0_03_00105", "Granny's Island - Coin Bag in Construction Site #1" },
            { "0_03_00104", "Granny's Island - Coin in Construction Site #1" },
            { "0_03_00103", "Granny's Island - Coin in Construction Site #2" },
            { "0_03_00114", "Granny's Island - Coin in Construction Site #3" },
            { "0_03_00111", "Granny's Island - Coin in Construction Site #4" },
            { "0_03_00108", "Granny's Island - Coin in Construction Site #5" },
            { "0_03_00113", "Granny's Island - Coin in Construction Site #6" },
            { "0_03_00110", "Granny's Island - Coin Bag in Construction Site #2" },
            { "0_03_00107", "Granny's Island - Coin in Construction Site #7" },
            { "0_03_00112", "Granny's Island - Coin in Construction Site #8" },
            { "0_03_00109", "Granny's Island - Coin in Construction Site #9" },
            { "0_03_00106", "Granny's Island - Coin in Construction Site #10" },
            { "0_01_00017", "Granny's Island - Gear - Fare from Morco" },
            { "0_03_00309", "Granny's Island - Coin on Roofs Near Hat World #1" },
            { "0_03_00308", "Granny's Island - Coin on Roofs Near Hat World #2" },
            { "0_03_00316", "Granny's Island - Coin on Roofs Near Hat World #3" },
            { "0_03_00374", "Granny's Island - Coin on Roofs Near Hat World #4" },
            { "0_03_00373", "Granny's Island - Coin on Roofs Near Hat World #5" },
            { "0_03_00375", "Granny's Island - Coin on Roofs Near Hat World #6" },
            { "0_03_00376", "Granny's Island - Coin on Roofs Near Hat World #7" },
            { "0_03_00377", "Granny's Island - Coin on Roofs Near Hat World #8" },
            { "0_03_00378", "Granny's Island - Coin Bag on Roofs Near Hat World #1" },
            { "0_03_00312", "Granny's Island - Coin Above Law Firm" },
            { "0_03_00171", "Granny's Island - Coin Across from Pizza Oven #1" },
            { "0_03_00251", "Granny's Island - Coin Across from Pizza Oven #2" },
            { "0_03_00261", "Granny's Island - Coin Across from Pizza Oven #3" },
            { "0_03_00262", "Granny's Island - Coin Across from Pizza Oven #4" },
            { "0_03_00263", "Granny's Island - Coin Across from Pizza Oven #5" },
            { "0_03_00264", "Granny's Island - Coin Across from Pizza Oven #6" },
            { "0_03_00265", "Granny's Island - Coin Across from Pizza Oven #7" },
            { "0_03_00266", "Granny's Island - Coin Across from Pizza Oven #8" },
            { "0_03_00267", "Granny's Island - Coin Across from Pizza Oven #9" },
            { "0_03_00268", "Granny's Island - Chest Across from Pizza Oven" },
            { "0_03_00209", "Granny's Island - Coin on Beach Near Cabins #1" },
            { "0_03_00208", "Granny's Island - Coin on Beach Near Cabins #2" },
            { "0_03_00212", "Granny's Island - Coin on Beach Near Cabins #3" },
            { "0_03_00211", "Granny's Island - Coin on Beach Near Cabins #4" },
            { "0_03_00215", "Granny's Island - Coin on Beach Near Cabins #5" },
            { "0_03_00214", "Granny's Island - Coin on Beach Near Cabins #6" },
            { "0_03_00218", "Granny's Island - Coin on Beach Near Cabins #7" },
            { "0_03_00217", "Granny's Island - Coin on Beach Near Cabins #8" },
            { "0_03_00221", "Granny's Island - Coin on Beach Near Cabins #9" },
            { "0_03_00220", "Granny's Island - Coin on Beach Near Cabins #10" },
            { "0_03_00295", "Granny's Island - Coin on Beachside Cliff #1" },
            { "0_03_00294", "Granny's Island - Coin on Beachside Cliff #2" },
            { "0_03_00293", "Granny's Island - Coin on Beachside Cliff #3" },
            { "0_03_00292", "Granny's Island - Coin on Beachside Cliff #4" },
            { "0_03_00291", "Granny's Island - Coin Bag on Beachside Cliff" },
            { "0_03_00200", "Granny's Island - Coin Under Bomb Bridge #1" },
            { "0_03_00195", "Granny's Island - Coin Under Bomb Bridge #2" },
            { "0_03_00190", "Granny's Island - Coin Under Bomb Bridge #3" },
            { "0_03_00199", "Granny's Island - Coin Under Bomb Bridge #4" },
            { "0_03_00194", "Granny's Island - Coin Under Bomb Bridge #5" },
            { "0_03_00189", "Granny's Island - Coin Under Bomb Bridge #6" },
            { "0_03_00198", "Granny's Island - Coin Under Bomb Bridge #7" },
            { "0_03_00193", "Granny's Island - Coin Under Bomb Bridge #8" },
            { "0_03_00188", "Granny's Island - Coin Under Bomb Bridge #9" },
            { "0_03_00197", "Granny's Island - Coin Under Bomb Bridge #10" },
            { "0_03_00192", "Granny's Island - Coin Under Bomb Bridge #11" },
            { "0_03_00187", "Granny's Island - Coin Under Bomb Bridge #12" },
            { "0_03_00196", "Granny's Island - Coin Under Bomb Bridge #13" },
            { "0_03_00191", "Granny's Island - Coin Under Bomb Bridge #14" },
            { "0_03_00186", "Granny's Island - Coin Under Bomb Bridge #15" },
            { "0_03_00576", "Granny's Island - Coin on City Tree #1" },
            { "0_03_00575", "Granny's Island - Coin on City Tree #2" },
            { "0_03_00579", "Granny's Island - Coin on City Tree #3" },
            { "0_03_00578", "Granny's Island - Coin on City Tree #4" },
            { "0_03_00577", "Granny's Island - Chest on City Tree" },
            { "0_03_00202", "Granny's Island - Coin Around Big Mountain #1" },
            { "0_03_00203", "Granny's Island - Coin Around Big Mountain #2" },
            { "0_03_00204", "Granny's Island - Coin Around Big Mountain #3" },
            { "0_03_00205", "Granny's Island - Coin Around Big Mountain #4" },
            { "0_03_00206", "Granny's Island - Coin Around Big Mountain #5" },
            { "0_03_00207", "Granny's Island - Coin Around Big Mountain #6" },
            { "0_03_00210", "Granny's Island - Coin Around Big Mountain #7" },
            { "0_03_00213", "Granny's Island - Coin Around Big Mountain #8" },
            { "0_03_00216", "Granny's Island - Coin Around Big Mountain #9" },
            { "0_03_00219", "Granny's Island - Coin Around Big Mountain #10" },
            { "0_03_00372", "Granny's Island - Coin on Ramp House Towards Sewers #1" },
            { "0_03_00371", "Granny's Island - Coin on Ramp House Towards Sewers #2" },
            { "0_03_00370", "Granny's Island - Coin on Ramp House Towards Sewers #3" },
            { "0_03_00412", "Granny's Island - Coin on Ramp House Towards Sewers #4" },
            { "0_03_00459", "Granny's Island - Coin on Ramp House Towards Sewers #5" },
            { "0_03_00115", "Granny's Island - Chest in UFO Crash Site Near City" },    // Typically, this gets removed when the rocket is created. This has been fixed.
            // Special rules
            { "0_03_00280", "Granny's Island - Safe on Ocean Pillar" },                 // Region Granny's Island Main & (B2 | (B1 & GP))
            { "0_03_00755", "Granny's Island - Safe on Granny's Statue" },              // Region Granny's Island Main & (J2 | (J1 & GP))
            { "0_03_00589", "Granny's Island - Coin Bag on Pillar Towards Sewer" },     // Region Granny's Island Main & (B1 | GP)
            { "0_01_00003", "Granny's Island - Gear - Oil Pump" },                      // Region Granny's Island Main & (SP | EX2)
            { "0_01_00014", "Granny's Island - Gear - Inside Spin Blocks" },            // Region Granny's Island Main & SP
            { "0_03_00548", "Granny's Island - Coin Bag on Brown Cliffside Cabin" },
            { "0_03_00311", "Granny's Island - Coin Bag on Green Cliffside Cabin" },
        };

        [Description("Granny's Island - Pipe Area")]
        public static Dictionary<string, string> GrannysIslandPipeArea = new()
        {
            { "0_03_00346", "Granny's Island - Coin Near Pipe on Hill by Lab #1" },
            { "0_03_00347", "Granny's Island - Coin Near Pipe on Hill by Lab #2" },
            { "0_03_00350", "Granny's Island - Coin Near Pipe on Hill by Lab #3" },
            { "0_03_00354", "Granny's Island - Coin Near Pipe on Hill by Lab #4" },
            { "0_03_00358", "Granny's Island - Coin Near Pipe on Hill by Lab #5" },
            { "0_03_00362", "Granny's Island - Coin Near Pipe on Hill by Lab #6" },
            { "0_03_00365", "Granny's Island - Coin Near Pipe on Hill by Lab #7" },
        };

        [Description("Granny's Island - Broken Pier Shallow")]
        public static Dictionary<string, string> GrannysIslandBrokenPierShallow = new()
        {
            { "0_03_00050", "Granny's Island - Coin on Broken Pier #1" },
            { "0_03_00051", "Granny's Island - Coin on Broken Pier #2" },
            { "0_03_00052", "Granny's Island - Coin on Broken Pier #3" },
            { "0_03_00053", "Granny's Island - Coin on Broken Pier #4" },
            { "0_03_00054", "Granny's Island - Coin on Broken Pier #5" },
            { "0_03_00055", "Granny's Island - Coin on Broken Pier #6" },
            { "0_03_00056", "Granny's Island - Coin on Broken Pier #7" },
            { "0_03_00057", "Granny's Island - Coin on Broken Pier #8" },
            { "0_03_00058", "Granny's Island - Coin on Broken Pier #9" },
        };

        [Description("Granny's Island - Broken Pier Deep")]
        public static Dictionary<string, string> GrannysIslandBrokenPierDeep = new()
        {
            { "0_03_00059", "Granny's Island - Coin on Broken Pier #10" },
            { "0_03_00060", "Granny's Island - Coin on Broken Pier #11" },
            { "0_03_00061", "Granny's Island - Coin on Broken Pier #12" },
            { "0_03_00063", "Granny's Island - Coin on Broken Pier #13" },
            { "0_03_00042", "Granny's Island - Coin on Broken Pier #14" },
            { "0_03_00041", "Granny's Island - Coin on Broken Pier #15" },
            { "0_03_00044", "Granny's Island - Coin on Broken Pier #16" },
            { "0_03_00062", "Granny's Island - Coin on Broken Pier #17" },
            { "0_01_00011", "Granny's Island - Gear - Broken Pier" },
        };

        [Description("Granny's Island - Lab Hill High Ground")]
        public static Dictionary<string, string> GrannysIslandLabHillHighGround = new()
        {
            { "0_03_00363", "Granny's Island - Coin on Hill Near Lab #1" },
            { "0_03_00359", "Granny's Island - Coin on Hill Near Lab #2" },
            { "0_03_00364", "Granny's Island - Coin on Hill Near Lab #3" },
            { "0_03_00360", "Granny's Island - Coin on Hill Near Lab #4" },
            { "0_03_00355", "Granny's Island - Coin on Hill Near Lab #5" },
            { "0_03_00361", "Granny's Island - Coin on Hill Near Lab #6" },
            { "0_03_00356", "Granny's Island - Coin on Hill Near Lab #7" },
            { "0_03_00351", "Granny's Island - Coin on Hill Near Lab #8" },
            { "0_03_00357", "Granny's Island - Coin on Hill Near Lab #9" },
            { "0_03_00352", "Granny's Island - Coin on Hill Near Lab #10" },
            { "0_03_00348", "Granny's Island - Coin on Hill Near Lab #11" },
            { "0_03_00353", "Granny's Island - Coin on Hill Near Lab #12" },
            { "0_03_00349", "Granny's Island - Coin on Hill Near Lab #13" },
            { "0_03_00539", "Granny's Island - Coin on Starting Area Walls #1" },
            { "0_03_00540", "Granny's Island - Coin on Starting Area Walls #2" },
            { "0_03_00541", "Granny's Island - Coin on Starting Area Walls #3" },
            { "0_03_00542", "Granny's Island - Coin on Starting Area Walls #4" },
            { "0_03_00533", "Granny's Island - Coin on Starting Area Walls #5" },
            { "0_03_00531", "Granny's Island - Coin on Starting Area Walls #6" },
            { "0_03_00529", "Granny's Island - Coin on Starting Area Walls #7" },
            { "0_03_00527", "Granny's Island - Coin on Starting Area Walls #8" },
            { "0_03_00525", "Granny's Island - Coin on Starting Area Walls #9" },
            { "0_03_00523", "Granny's Island - Coin on Starting Area Walls #10" },
            { "0_03_00521", "Granny's Island - Coin on Starting Area Walls #11" },
            { "0_03_00519", "Granny's Island - Coin on Starting Area Walls #12" },
            { "0_03_00517", "Granny's Island - Coin on Starting Area Walls #13" },
            { "0_03_00515", "Granny's Island - Coin on Starting Area Walls #14" },
            { "0_03_00513", "Granny's Island - Coin on Starting Area Walls #15" },
            { "0_03_00511", "Granny's Island - Coin on Starting Area Walls #16" },
            { "0_03_00509", "Granny's Island - Coin on Starting Area Walls #17" },
            { "0_03_00507", "Granny's Island - Coin on Starting Area Walls #18" },
            { "0_03_00505", "Granny's Island - Coin on Starting Area Walls #19" },
            { "0_03_00502", "Granny's Island - Coin on Starting Area Walls #20" },
            { "0_03_00501", "Granny's Island - Coin on Starting Area Walls #21" },
            { "0_03_00500", "Granny's Island - Coin on Starting Area Walls #22" },
            { "0_03_00499", "Granny's Island - Coin on Starting Area Walls #23" },
            { "0_03_00498", "Granny's Island - Coin on Starting Area Walls #24" },
            { "0_03_00497", "Granny's Island - Coin on Starting Area Walls #25" },
            { "0_03_00496", "Granny's Island - Coin on Starting Area Walls #26" },
            { "0_03_00495", "Granny's Island - Coin on Starting Area Walls #27" },
            { "0_03_00493", "Granny's Island - Coin on Starting Area Walls #28" },
            { "0_03_00492", "Granny's Island - Coin on Starting Area Walls #29" },
            { "0_03_00491", "Granny's Island - Coin on Starting Area Walls #30" },
            { "0_03_00490", "Granny's Island - Coin on Starting Area Walls #31" },
            { "0_03_00489", "Granny's Island - Coin on Starting Area Walls #32" },
            { "0_03_00488", "Granny's Island - Coin on Starting Area Walls #33" },
            { "0_03_00487", "Granny's Island - Coin on Starting Area Walls #34" },
            { "0_03_00486", "Granny's Island - Coin on Starting Area Walls #35" },
            { "0_03_00504", "Granny's Island - Coin on Starting Area Walls #36" },
            { "0_03_00506", "Granny's Island - Coin on Starting Area Walls #37" },
            { "0_03_00508", "Granny's Island - Coin on Starting Area Walls #38" },
            { "0_03_00510", "Granny's Island - Coin on Starting Area Walls #39" },
            { "0_03_00512", "Granny's Island - Coin on Starting Area Walls #40" },
            { "0_03_00514", "Granny's Island - Coin on Starting Area Walls #41" },
            { "0_03_00516", "Granny's Island - Coin on Starting Area Walls #42" },
            { "0_03_00518", "Granny's Island - Coin on Starting Area Walls #43" },
            { "0_03_00520", "Granny's Island - Coin on Starting Area Walls #44" },
            { "0_03_00522", "Granny's Island - Coin on Starting Area Walls #45" },
            { "0_03_00524", "Granny's Island - Coin on Starting Area Walls #46" },
            { "0_03_00526", "Granny's Island - Coin on Starting Area Walls #47" },
            { "0_03_00528", "Granny's Island - Coin on Starting Area Walls #48" },
            { "0_03_00530", "Granny's Island - Coin on Starting Area Walls #49" },
            { "0_03_00532", "Granny's Island - Coin on Starting Area Walls #50" },
            { "0_03_00535", "Granny's Island - Coin on Starting Area Walls #51" },
            { "0_03_00536", "Granny's Island - Coin on Starting Area Walls #52" },
            { "0_03_00537", "Granny's Island - Coin on Starting Area Walls #53" },
            { "0_03_00538", "Granny's Island - Coin on Starting Area Walls #54" },
            { "0_03_00543", "Granny's Island - Coin Bag on Starting Area Walls #1" },
            { "0_03_00503", "Granny's Island - Coin Bag on Starting Area Walls #2" },
            { "0_03_00494", "Granny's Island - Coin Bag on Starting Area Walls #3" },
            { "0_03_00485", "Granny's Island - Coin Bag on Starting Area Walls #4" },
            { "0_03_00534", "Granny's Island - Coin Bag on Starting Area Walls #5" },
            { "0_03_00297", "Granny's Island - Coin on Cliff Behind Starting Area #1" },
            { "0_03_00314", "Granny's Island - Coin on Cliff Behind Starting Area #2" },
            { "0_03_00257", "Granny's Island - Coin on Cliff Behind Starting Area #3" },
            { "0_03_00256", "Granny's Island - Coin on Cliff Behind Starting Area #4" },
            { "0_03_00255", "Granny's Island - Coin on Cliff Behind Starting Area #5" },
            { "0_03_00313", "Granny's Island - Coin on Cliff Behind Starting Area #6" },
            { "0_03_00296", "Granny's Island - Coin on Cliff Behind Starting Area #7" },
        };

        [Description("Granny's Island - Expert 1 High Ground")]
        public static Dictionary<string, string> GrannysIslandExpert1HighGround = new() // Region Granny's Island Main & (EX1 | J1 | B1 | GP)
        {
            { "0_03_00300", "Granny's Island - Coin on Roofs Behind Granny's Statue"},
            // Everything below this requires an explosion bounce.
            // Not *too* precise but definitely silly to require moveless
            // Some of these are decently tricky with just B1 but not too crazy
            { "0_03_00662", "Granny's Island - Coin in Mountain Tunnel #1" },
            { "0_03_00661", "Granny's Island - Coin in Mountain Tunnel #2" },
            { "0_03_00660", "Granny's Island - Coin in Mountain Tunnel #3" },
            { "0_03_00659", "Granny's Island - Coin in Mountain Tunnel #4" },
            { "0_03_00658", "Granny's Island - Coin in Mountain Tunnel #5" },
            { "0_03_00657", "Granny's Island - Coin in Mountain Tunnel #6" },
            { "0_03_00656", "Granny's Island - Coin in Mountain Tunnel #7" },
            { "0_03_00701", "Granny's Island - Coin After Mountain Tunnel #1" },
            { "0_03_00698", "Granny's Island - Coin After Mountain Tunnel #2" },
            { "0_03_00697", "Granny's Island - Coin After Mountain Tunnel #3" },
            { "0_03_00682", "Granny's Island - Coin After Mountain Tunnel #4" },
            { "0_03_00700", "Granny's Island - Coin After Mountain Tunnel #5" },
            { "0_03_00696", "Granny's Island - Coin After Mountain Tunnel #6" },
            { "0_03_00681", "Granny's Island - Coin After Mountain Tunnel #7" },
            { "0_03_00699", "Granny's Island - Coin After Mountain Tunnel #8" },
            { "0_03_00695", "Granny's Island - Coin After Mountain Tunnel #9" },
            { "0_03_00708", "Granny's Island - Coin After Mountain Tunnel #10" },
            { "0_03_00713", "Granny's Island - Coin After Mountain Tunnel #11" },
            { "0_03_00712", "Granny's Island - Coin After Mountain Tunnel #12" },
            { "0_03_00711", "Granny's Island - Coin After Mountain Tunnel #13" },
            { "0_03_00710", "Granny's Island - Coin After Mountain Tunnel #14" },
            { "0_03_00709", "Granny's Island - Coin After Mountain Tunnel #15" },
            { "0_03_00749", "Granny's Island - Coin Bag on Mountain Ramp House" },
            { "0_03_00610", "Granny's Island - Coin on Grassy Beachside Cliff #1" },
            { "0_03_00609", "Granny's Island - Coin on Grassy Beachside Cliff #2" },
            { "0_03_00608", "Granny's Island - Coin on Grassy Beachside Cliff #3" },
            { "0_03_00607", "Granny's Island - Coin on Grassy Beachside Cliff #4" },
            { "0_03_00606", "Granny's Island - Coin on Grassy Beachside Cliff #5" },
            { "0_03_00605", "Granny's Island - Coin on Grassy Beachside Cliff #6" },
            { "0_03_00612", "Granny's Island - Coin on Grassy Beachside Cliff #7" },
            { "0_03_00625", "Granny's Island - Coin on Grassy Beachside Cliff #8" },
            { "0_03_00622", "Granny's Island - Coin on Grassy Beachside Cliff #9" },
            { "0_03_00619", "Granny's Island - Coin on Grassy Beachside Cliff #10" },
            { "0_03_00624", "Granny's Island - Coin in Cliff Face #1" },
            { "0_03_00621", "Granny's Island - Coin in Cliff Face #2" },
            { "0_03_00620", "Granny's Island - Coin in Cliff Face #3" },
            { "0_03_00623", "Granny's Island - Coin in Cliff Face #4" },
            { "0_03_00626", "Granny's Island - Coin in Cliff Face #5" },
            { "0_03_00628", "Granny's Island - Coin in Cliff Face #6" },
            { "0_03_00629", "Granny's Island - Coin in Cliff Face #7" },
            { "0_01_00008", "Granny's Island - Gear - In Cliff Face" },
            { "0_21_00001", "Granny's Island - Cheese on Mountain" },
            // Requires short-range bomb luring of repeatable bombs
            { "0_03_00318", "Granny's Island - Coin Bag on Roofs Behind Granny's Statue" },
            { "0_03_00396", "Granny's Island - Chest on Roofs Behind Granny's Statue" },
            { "0_03_00465", "Granny's Island - Coin on Path to Granny's Statue #1" },
            { "0_03_00466", "Granny's Island - Coin on Path to Granny's Statue #2" },
            { "0_03_00467", "Granny's Island - Coin on Path to Granny's Statue #3" },
            { "0_03_00469", "Granny's Island - Coin on Path to Granny's Statue #4" },
            { "0_03_00468", "Granny's Island - Coin on Path to Granny's Statue #5" },
            { "0_03_00547", "Granny's Island - Coin on Path to Granny's Statue #6" },
            { "0_03_00574", "Granny's Island - Coin on Path to Granny's Statue #7" },
            { "0_03_00573", "Granny's Island - Coin Bag on Path to Granny's Statue" },
            { "0_01_00005", "Granny's Island - Gear - Granny's Statue" },
            { "0_03_00462", "Granny's Island - Coin on Roof in Front of Granny's Statue #1" },
            { "0_03_00463", "Granny's Island - Coin on Roof in Front of Granny's Statue #2" },
            { "0_03_00473", "Granny's Island - Coin on Roof in Front of Granny's Statue #3" },
            { "0_03_00464", "Granny's Island - Coin on Roof in Front of Granny's Statue #4" },
            { "0_03_00474", "Granny's Island - Coin Bag on Roof in Front of Granny's Statue" },
        };
        
        [Description("Granny's Island - Expert 2 High Ground")]
        public static Dictionary<string, string> GrannysIslandExpert2HighGround = new() // Region Granny's Island Main & (EX2 | J1 | B1 | GP)
        {
            // Drive along the railing
            { "0_03_00270", "Granny's Island - Coin Bag on Power Shovel" },
            // Requires one-off Bomb luring
            { "0_03_00424", "Granny's Island - Coin on Hill By Cloro-Phil #1" },
            { "0_03_00423", "Granny's Island - Coin on Hill By Cloro-Phil #2" },
            { "0_03_00427", "Granny's Island - Coin on Hill By Cloro-Phil #3" },
            { "0_03_00472", "Granny's Island - Coin on Hill By Cloro-Phil #4" },
            { "0_03_00471", "Granny's Island - Coin on Hill By Cloro-Phil #5" },
            { "0_03_00470", "Granny's Island - Coin on Hill By Cloro-Phil #6" },
            { "0_03_00426", "Granny's Island - Coin on Hill By Cloro-Phil #7" },
            // Moveless requires a one-off bomb bounce and then requires precise air movement to reach this cliff face
            // If you mess up, you have to die to respawn the bomb
            { "0_01_00018", "Granny's Island - Gear - From 3 Times MMA World Champion!" },
            { "0_03_00706", "Granny's Island - Coin Near 3 Times MMA World Champion! #1" },
            { "0_03_00705", "Granny's Island - Coin Near 3 Times MMA World Champion! #2" },
            { "0_03_00703", "Granny's Island - Coin Near 3 Times MMA World Champion! #3" },
            { "0_03_00702", "Granny's Island - Coin Near 3 Times MMA World Champion! #4" },
            { "0_03_00704", "Granny's Island - Coin Bag Near 3 Times MMA World Champion!" },
            // Repeatable but long-distance Bomb Luring
            { "0_03_00422", "Granny's Island - Coin in Beach Cove #1" },
            { "0_03_00421", "Granny's Island - Coin in Beach Cove #2" },
            { "0_03_00420", "Granny's Island - Coin in Beach Cove #3" },
            { "0_03_00418", "Granny's Island - Coin in Beach Cove #4" },
            { "0_03_00417", "Granny's Island - Coin in Beach Cove #5" },
            { "0_03_00416", "Granny's Island - Coin in Beach Cove #6" },
            { "0_01_00002", "Granny's Island - Gear - Beach Cove" },
            { "0_03_00394", "Granny's Island - Coin Bag on Roof by Spin Blocks #1" },
            { "0_03_00395", "Granny's Island - Coin Bag on Roof by Spin Blocks #2" },
            { "0_03_00397", "Granny's Island - Coin Bag on Roof by Spin Blocks #3" },
            { "0_03_00382", "Granny's Island - Coin on Roof by Spin Blocks #1" },
            { "0_03_00383", "Granny's Island - Coin on Roof by Spin Blocks #2" },
            { "0_03_00381", "Granny's Island - Coin on Roof Ramp Towards Gym Gears #1" },
            { "0_03_00380", "Granny's Island - Coin on Roof Ramp Towards Gym Gears #2" },
            { "0_03_00393", "Granny's Island - Coin on Roof Ramp Towards Gym Gears #3" },
            { "0_03_00413", "Granny's Island - Coin on Roof Ramp Towards Gym Gears #4" },
            { "0_03_00425", "Granny's Island - Coin on Roof Ramp Towards Gym Gears #5" },
            { "0_03_00546", "Granny's Island - Coin on Roof by Oil Pump #1" },
            { "0_03_00545", "Granny's Island - Coin on Roof by Oil Pump #2" },
            { "0_03_00544", "Granny's Island - Coin on Roof by Oil Pump #3" },
            { "0_01_00009", "Granny's Island - Gear - On Roof by Oil Pump" },
            { "0_03_00414", "Granny's Island - Coin on Roof by Construction Site #1" },
            { "0_03_00415", "Granny's Island - Coin on Roof by Construction Site #2" },
            { "0_03_00460", "Granny's Island - Coin on Roof by Construction Site #3" },
            { "0_03_00461", "Granny's Island - Coin Bag on Roof by Construction Site" },
            { "0_03_00298", "Granny's Island - Coin on Roof Next to Pizza Oven #1" },
            { "0_03_00307", "Granny's Island - Coin on Roof Next to Pizza Oven #2" },
            { "0_03_00315", "Granny's Island - Coin on Roof Next to Pizza Oven #3" },
            { "0_03_00368", "Granny's Island - Coin on Roof Next to Pizza Oven #4" },
            { "0_03_00369", "Granny's Island - Coin Bag on Roof Next to Pizza Oven" },
            { "0_03_00453", "Granny's Island - Coin on Stone Arch on Beach #1" },
            { "0_03_00455", "Granny's Island - Coin on Stone Arch on Beach #2" },
            { "0_03_00458", "Granny's Island - Coin on Stone Arch on Beach #3" },
            { "0_03_00457", "Granny's Island - Coin on Stone Arch on Beach #4" },
            { "0_03_00456", "Granny's Island - Coin on Stone Arch on Beach #5" },
            { "0_03_00454", "Granny's Island - Coin Bag on Stone Arch on Beach" },
            { "0_01_00012", "Granny's Island - Gear - Gym Gears Roof" },
            { "0_03_00562", "Granny's Island - Coin Above Pipe on Hill by Lab #1" },
            { "0_03_00565", "Granny's Island - Coin Above Pipe on Hill by Lab #2" },
            { "0_03_00568", "Granny's Island - Coin Above Pipe on Hill by Lab #3" },
            { "0_03_00563", "Granny's Island - Coin Above Pipe on Hill by Lab #4" },
            { "0_03_00566", "Granny's Island - Coin Above Pipe on Hill by Lab #5" },
            { "0_03_00569", "Granny's Island - Coin Above Pipe on Hill by Lab #6" },
            { "0_03_00564", "Granny's Island - Coin Above Pipe on Hill by Lab #7" },
            { "0_03_00567", "Granny's Island - Coin Above Pipe on Hill by Lab #8" },
            { "0_03_00570", "Granny's Island - Coin Above Pipe on Hill by Lab #9" },
        };
        
        [Description("Granny's Island - High Ground")]
        public static Dictionary<string, string> GrannysIslandHighGround = new()
        {
            { "0_03_00273", "Granny's Island - Coin on Stone Island #1" },
            { "0_03_00274", "Granny's Island - Coin on Stone Island #2" },
            { "0_03_00275", "Granny's Island - Coin on Stone Island #3" },
            { "0_03_00277", "Granny's Island - Coin on Stone Island #4" },
            { "0_03_00278", "Granny's Island - Coin on Stone Island #5" },
            { "0_03_00279", "Granny's Island - Coin on Stone Island #6" },
            { "0_03_00276", "Granny's Island - Coin Bag on Stone Island" },
            { "0_03_00767", "Granny's Island - Coin on Stone Arch on Top of Mountain #1" },
            { "0_03_00765", "Granny's Island - Coin on Stone Arch on Top of Mountain #2" },
            { "0_03_00764", "Granny's Island - Coin on Stone Arch on Top of Mountain #3" },
            { "0_03_00763", "Granny's Island - Coin on Stone Arch on Top of Mountain #4" },
            { "0_03_00791", "Granny's Island - Coin on Stone Arch on Top of Mountain #5" },
            { "0_03_00795", "Granny's Island - Coin on Stone Arch on Top of Mountain #6" },
            { "0_03_00794", "Granny's Island - Coin on Stone Arch on Top of Mountain #7" },
            { "0_03_00366", "Granny's Island - Chest on Stone Arch in Water" },
            { "0_03_00367", "Granny's Island - Coin on Stone Arch in Water #1" },
            { "0_03_00392", "Granny's Island - Coin on Stone Arch in Water #2" },
            { "0_03_00779", "Granny's Island - Coin Near Lighthouse #1" },
            { "0_03_00780", "Granny's Island - Coin Near Lighthouse #2" },
            { "0_03_00781", "Granny's Island - Coin Near Lighthouse #3" },
            { "0_03_00782", "Granny's Island - Coin Near Lighthouse #4" },
            { "0_03_00783", "Granny's Island - Coin Near Lighthouse #5" },
            { "0_03_00784", "Granny's Island - Coin Near Lighthouse #6" },
            { "0_03_00785", "Granny's Island - Coin Near Lighthouse #7" },
            { "0_03_00786", "Granny's Island - Coin Near Lighthouse #8" },
            { "0_03_00787", "Granny's Island - Coin Near Lighthouse #9" },
            { "0_03_00788", "Granny's Island - Coin Near Lighthouse #10" },
            { "0_03_00768", "Granny's Island - Coin Under Ramp Towards Lighthouse #1" },
            { "0_03_00769", "Granny's Island - Coin Under Ramp Towards Lighthouse #2" },
            { "0_03_00770", "Granny's Island - Coin Under Ramp Towards Lighthouse #3" },
            { "0_03_00771", "Granny's Island - Coin Under Ramp Towards Lighthouse #4" },
            { "0_03_00772", "Granny's Island - Coin Under Ramp Towards Lighthouse #5" },
            { "0_03_00773", "Granny's Island - Coin Under Ramp Towards Lighthouse #6" },
            { "0_03_00774", "Granny's Island - Coin Under Ramp Towards Lighthouse #7" },
            { "0_03_00775", "Granny's Island - Coin Under Ramp Towards Lighthouse #8" },
            { "0_03_00776", "Granny's Island - Coin Under Ramp Towards Lighthouse #9" },
            { "0_03_00777", "Granny's Island - Coin Under Ramp Towards Lighthouse #10" },
            { "0_03_00778", "Granny's Island - Coin Under Ramp Towards Lighthouse #11" },
            { "0_03_00766", "Granny's Island - Coin on Ramp Towards Lighthouse #1" },
            { "0_03_00792", "Granny's Island - Coin on Ramp Towards Lighthouse #2" },
            { "0_03_00796", "Granny's Island - Coin on Ramp Towards Lighthouse #3" },
            { "0_03_00799", "Granny's Island - Coin on Ramp Towards Lighthouse #4" },
            { "0_03_00801", "Granny's Island - Coin on Ramp Towards Lighthouse #5" },
            { "0_03_00802", "Granny's Island - Coin on Ramp Towards Lighthouse #6" },
            { "0_03_00804", "Granny's Island - Coin on Ramp Towards Lighthouse #7" },
        };

        [Description("Granny's Island - In the Sky")]
        public static Dictionary<string, string> GrannysIslandInTheSky = new()
        {
            { "0_01_00001", "Granny's Island - Gear - Lighthouse" },
            { "0_01_00015", "Granny's Island - Gear - In the Clouds" },
        };

        [Description("Granny's Island - Arch Near Construction Site")]
        public static Dictionary<string, string> GrannysIslandConstructionArch = new()
        {
            { "0_03_00592", "Granny's Island - Coin on Arch Near Construction Site #1" },
            { "0_03_00593", "Granny's Island - Coin on Arch Near Construction Site #2" },
            { "0_03_00594", "Granny's Island - Coin on Arch Near Construction Site #3" },
            { "0_03_00595", "Granny's Island - Coin on Arch Near Construction Site #4" },
            { "0_03_00596", "Granny's Island - Chest on Arch Near Construction Site" },
        };

        [Description("Granny's Island - Ocean Pillar")]
        public static Dictionary<string, string> GrannysIslandOceanPillar = new()
        {
            { "0_03_00588", "Granny's Island - Coin on Ocean Pillar Towards Sewer #1" },
            { "0_03_00587", "Granny's Island - Coin on Ocean Pillar Towards Sewer #2" },
            { "0_03_00586", "Granny's Island - Coin on Ocean Pillar Towards Sewer #3" },
            { "0_03_00585", "Granny's Island - Coin on Ocean Pillar Towards Sewer #4" },
            { "0_01_00006", "Granny's Island - Gear - On Ocean Pillar Towards Sewer" },
        };

        [Description("Granny's Island - Coins on Top of Rocket")]
        public static Dictionary<string, string> GrannysIslandRocketTopCoins = new()
        {
            { "0_03_00798", "Granny's Island - Chest on Top of Rocket" },
            { "0_03_00800", "Granny's Island - Coin on Top of Rocket #1" },
            { "0_03_00803", "Granny's Island - Coin on Top of Rocket #2" },
            { "0_03_00807", "Granny's Island - Coin on Top of Rocket #3" },
            { "0_03_00808", "Granny's Island - Coin on Top of Rocket #4" },
            { "0_03_00834", "Granny's Island - Coin on Top of Rocket #5" },
        };

        [Description("Granny's Island - Gear on Top of Rocket")]
        public static Dictionary<string, string> GrannysIslandRocketTopGear = new()
        {
            { "0_01_00020", "Granny's Island - Gear - On Top of Rocket" },
        };

        [Description("Granny's Island - First Island Towards Sewer")]
        public static Dictionary<string, string> GrannysIslandTowardsSewerIsland1 = new()
        {
            { "0_03_00411", "Granny's Island - Coin on First Island Towards Sewers #1" },
            { "0_03_00410", "Granny's Island - Coin on First Island Towards Sewers #2" },
            { "0_03_00407", "Granny's Island - Coin on First Island Towards Sewers #3" },
            { "0_03_00406", "Granny's Island - Coin on First Island Towards Sewers #4" },
            { "0_03_00409", "Granny's Island - Coin Bag on First Island Towards Sewers #1" },
            { "0_03_00408", "Granny's Island - Coin Bag on First Island Towards Sewers #2" },
        };

        [Description("Granny's Island - Second Island Towards Sewer")]
        public static Dictionary<string, string> GrannysIslandTowardsSewerIsland2 = new()
        {
            { "0_03_00094", "Granny's Island - Coin on Second Island Towards Sewer #1" },
            { "0_03_00091", "Granny's Island - Coin on Second Island Towards Sewer #2" },
            { "0_03_00090", "Granny's Island - Coin on Second Island Towards Sewer #3" },
            { "0_03_00093", "Granny's Island - Coin on Second Island Towards Sewer #4" },
            { "0_03_00092", "Granny's Island - Coin Bag on Second Island Towards Sewer" },
        };

        [Description("Granny's Island - Tree on Second Island Towards Sewer")]
        public static Dictionary<string, string> GrannysIslandTowardsSewerIsland2Tree = new()
        {
            { "0_03_00305", "Granny's Island - Coin on Tree on Second Island Towards Sewer #1" },
            { "0_03_00306", "Granny's Island - Coin on Tree on Second Island Towards Sewer #2" },
            { "0_03_00303", "Granny's Island - Coin on Tree on Second Island Towards Sewer #3" },
            { "0_03_00302", "Granny's Island - Coin on Tree on Second Island Towards Sewer #4" },
            { "0_03_00304", "Granny's Island - Chest on Tree on Second Island Towards Sewer" },
        };

        [Description("Granny's Island - Sewer Island")]
        public static Dictionary<string, string> GrannysIslandSewerIsland = new()
        {
            { "0_03_00095", "Granny's Island - Coin on Sewer Island #1" },
            { "0_03_00102", "Granny's Island - Coin on Sewer Island #2" },
            { "0_03_00155", "Granny's Island - Coin on Sewer Island #3" },
            { "0_03_00250", "Granny's Island - Coin on Sewer Island #4" },
            { "0_03_00260", "Granny's Island - Coin on Sewer Island #5" },
            { "0_03_00258", "Granny's Island - Coin on Sewer Island #6" },
            { "0_03_00249", "Granny's Island - Coin on Sewer Island #7" },
            { "0_03_00152", "Granny's Island - Coin on Sewer Island #8" },
            { "0_03_00101", "Granny's Island - Coin on Sewer Island #9" },
            { "0_03_00089", "Granny's Island - Coin on Sewer Island #10" },
            { "0_03_00259", "Granny's Island - Chest on Sewer Island" },
        };

        [Description("Granny's Island - Sewer Island Upper")]
        public static Dictionary<string, string> GrannysIslandSewerIslandUpper = new()
        {
            { string.Empty, nameof(GrannysIslandSewerIslandUpper) + " - !PLACEHOLDER!" }
        };

        [Description("Granny's Island - Island Past Cloro-Phil")]
        public static Dictionary<string, string> GrannysIslandCloroPhilIsland = new()
        {
            { "0_03_00287", "Granny's Island - Coin on Island Past Cloro-Phil #1" },
            { "0_03_00286", "Granny's Island - Coin on Island Past Cloro-Phil #2" },
            { "0_03_00290", "Granny's Island - Coin on Island Past Cloro-Phil #3" },
            { "0_03_00289", "Granny's Island - Coin on Island Past Cloro-Phil #4" },
            { "0_03_00285", "Granny's Island - Coin on Island Past Cloro-Phil #5" },
            { "0_03_00284", "Granny's Island - Coin on Island Past Cloro-Phil #6" },
            { "0_03_00282", "Granny's Island - Coin on Island Past Cloro-Phil #7" },
            { "0_03_00283", "Granny's Island - Coin on Island Past Cloro-Phil #8" },
            { "0_03_00288", "Granny's Island - Coin Bag on Island Past Cloro-Phil" },
            { "0_03_00281", "Granny's Island - Chest on Island Past Cloro-Phil" },
        };

        [Description("Granny's Island - High Pillar by Lab")]
        public static Dictionary<string, string> GrannysIslandHighPillarByLab = new()
        {
            { "0_03_00633", "Granny's Island - Coin on High Pillar by Lab #1" },
            { "0_03_00638", "Granny's Island - Coin on High Pillar by Lab #2" },
            { "0_03_00643", "Granny's Island - Coin on High Pillar by Lab #3" },
            { "0_03_00634", "Granny's Island - Coin on High Pillar by Lab #4" },
            { "0_03_00639", "Granny's Island - Coin on High Pillar by Lab #5" },
            { "0_03_00644", "Granny's Island - Coin on High Pillar by Lab #6" },
            { "0_03_00635", "Granny's Island - Coin on High Pillar by Lab #7" },
            { "0_03_00640", "Granny's Island - Coin on High Pillar by Lab #8" },
            { "0_03_00645", "Granny's Island - Coin on High Pillar by Lab #9" },
            { "0_03_00636", "Granny's Island - Coin on High Pillar by Lab #10" },
            { "0_03_00641", "Granny's Island - Coin on High Pillar by Lab #11" },
            { "0_03_00646", "Granny's Island - Coin on High Pillar by Lab #12" },
            { "0_03_00637", "Granny's Island - Coin on High Pillar by Lab #13" },
            { "0_03_00642", "Granny's Island - Coin on High Pillar by Lab #14" },
            { "0_03_00647", "Granny's Island - Coin on High Pillar by Lab #15" },
            // Special Rules
            { "0_01_00007", "Granny's Island - Gear - High Pillar by Lab" },            // Region Granny's Island - High Pillar by Lab & (J1 | GP)
        };

        [Description("Granny's Island - Crash Again Island")]
        public static Dictionary<string, string> GrannysIslandCrashAgainIsland = new()
        {
            { string.Empty, nameof(GrannysIslandCrashAgainIsland) + " - !PLACEHOLDER!" }
        };

        [Description("Granny's Island - Crash Again Roof")]
        public static Dictionary<string, string> GrannysIslandCrashAgainRoof = new()
        {
            { string.Empty, nameof(GrannysIslandCrashAgainRoof) + " - !PLACEHOLDER!" }
        };

        [Description("Crash Again - Starting Area")]
        public static Dictionary<string, string> HubCrashAgainStartingArea = new()
        {
            { "0_09_00613", "Crash Again - Checkpoint" },
        };

        [Description("Crash Again - End")]
        public static Dictionary<string, string> HubCrashAgainEnd = new()
        {
            { "0_01_00010", "Crash Again - Gear" },
        };

        [Description("Law Firm - Entrance")]
        public static Dictionary<string, string> HubLawFirm = new()
        {
            { string.Empty, nameof(HubLawFirm) + " - !PLACEHOLDER!" }
        };

        [Description("Law Firm - Ledges")]
        public static Dictionary<string, string> HubLawFirmJump = new()
        {
            { "0_03_00399", "Law Firm - Coin #1" },
            { "0_03_00400", "Law Firm - Coin #2" },
            { "0_03_00401", "Law Firm - Coin #3" },
            { "0_03_00402", "Law Firm - Coin #4" },
            { "0_03_00403", "Law Firm - Coin #5" },
            { "0_03_00404", "Law Firm - Coin #6" },
            { "0_03_00405", "Law Firm - Coin #7" },
            { "0_03_00452", "Law Firm - Coin #8" },
            { "0_03_00451", "Law Firm - Coin #9" },
            { "0_03_00450", "Law Firm - Coin #10" },
            { "0_03_00449", "Law Firm - Coin #11" },
            { "0_03_00448", "Law Firm - Coin #12" },
            { "0_03_00447", "Law Firm - Coin #13" },
            { "0_03_00446", "Law Firm - Coin #14" },
            { "0_03_00484", "Law Firm - Coin #15" },
            { "0_03_00483", "Law Firm - Coin #16" },
            { "0_03_00482", "Law Firm - Coin #17" },
            { "0_03_00481", "Law Firm - Coin #18" },
            { "0_03_00480", "Law Firm - Coin #19" },
            { "0_03_00479", "Law Firm - Coin #20" },
            { "0_03_00478", "Law Firm - Coin #21" },
            { "0_03_00555", "Law Firm - Coin #22" },
            { "0_03_00556", "Law Firm - Coin #23" },
            { "0_03_00557", "Law Firm - Coin #24" },
            { "0_03_00559", "Law Firm - Coin #25" },
            { "0_03_00560", "Law Firm - Coin #26" },
            { "0_03_00561", "Law Firm - Coin #27" },
            { "0_01_00023", "Law Firm - Gear" },
        };

        [Description("Ice Cream Truck - Lower Path")]
        public static Dictionary<string, string> HubIceCreamTruckBase = new()
        {
            { "0_09_01440", "Ice Cream Truck - Checkpoint" },
            { "0_03_00075", "Ice Cream Truck - Coin on First Island #1" },
            { "0_03_00080", "Ice Cream Truck - Coin on First Island #2" },
            { "0_03_00074", "Ice Cream Truck - Coin on First Island #3" },
            { "0_03_00079", "Ice Cream Truck - Coin on First Island #4" },
            { "0_03_00084", "Ice Cream Truck - Coin on First Island #5" },
            { "0_03_00073", "Ice Cream Truck - Coin on First Island #6" },
            { "0_03_00078", "Ice Cream Truck - Coin on First Island #7" },
            { "0_03_00083", "Ice Cream Truck - Coin on First Island #8" },
            { "0_03_00072", "Ice Cream Truck - Coin on First Island #9" },
            { "0_03_00077", "Ice Cream Truck - Coin on First Island #10" },
            { "0_03_00082", "Ice Cream Truck - Coin on First Island #11" },
            { "0_03_00071", "Ice Cream Truck - Coin on First Island #12" },
            { "0_03_00076", "Ice Cream Truck - Coin on First Island #13" },
            { "0_03_00081", "Ice Cream Truck - Coin on First Island #14" },
            { "0_03_00132", "Ice Cream Truck - Coin on Second Island #1" },
            { "0_03_00128", "Ice Cream Truck - Coin on Second Island #2" },
            { "0_03_00124", "Ice Cream Truck - Coin on Second Island #3" },
            { "0_03_00131", "Ice Cream Truck - Coin on Second Island #4" },
            { "0_03_00127", "Ice Cream Truck - Coin on Second Island #5" },
            { "0_03_00123", "Ice Cream Truck - Coin on Second Island #6" },
            { "0_03_00130", "Ice Cream Truck - Coin on Second Island #7" },
            { "0_03_00126", "Ice Cream Truck - Coin on Second Island #8" },
            { "0_03_00122", "Ice Cream Truck - Coin on Second Island #9" },
            { "0_03_00129", "Ice Cream Truck - Coin on Second Island #10" },
            { "0_03_00125", "Ice Cream Truck - Coin on Second Island #11" },
            { "0_03_00121", "Ice Cream Truck - Coin on Second Island #12" },
            { "0_03_00134", "Ice Cream Truck - Coin Circling Lower Gear #1" },
            { "0_03_00135", "Ice Cream Truck - Coin Circling Lower Gear #2" },
            { "0_03_00137", "Ice Cream Truck - Coin Circling Lower Gear #3" },
            { "0_03_00139", "Ice Cream Truck - Coin Circling Lower Gear #4" },
            { "0_03_00141", "Ice Cream Truck - Coin Circling Lower Gear #5" },
            { "0_03_00143", "Ice Cream Truck - Coin Circling Lower Gear #6" },
            { "0_03_00145", "Ice Cream Truck - Coin Circling Lower Gear #7" },
            { "0_03_00148", "Ice Cream Truck - Coin Circling Lower Gear #8" },
            { "0_03_00147", "Ice Cream Truck - Coin Circling Lower Gear #9" },
            { "0_03_00146", "Ice Cream Truck - Coin Circling Lower Gear #10" },
            { "0_03_00144", "Ice Cream Truck - Coin Circling Lower Gear #11" },
            { "0_03_00142", "Ice Cream Truck - Coin Circling Lower Gear #12" },
            { "0_03_00140", "Ice Cream Truck - Coin Circling Lower Gear #13" },
            { "0_03_00138", "Ice Cream Truck - Coin Circling Lower Gear #14" },
            { "0_03_00136", "Ice Cream Truck - Coin Circling Lower Gear #15" },
            { "0_03_00133", "Ice Cream Truck - Coin Circling Lower Gear #16" },
            { "0_01_00022", "Ice Cream Truck - Gear - Lower Path in Bomb Block" }
        };

        [Description("Ice Cream Truck - Upper Path")]
        public static Dictionary<string, string> HubIceCreamTruckHighGround = new()
        {
            { "0_03_00330", "Ice Cream Truck - Coin on Upper Grassy Area #1" },
            { "0_03_00326", "Ice Cream Truck - Coin on Upper Grassy Area #2" },
            { "0_03_00332", "Ice Cream Truck - Coin on Upper Grassy Area #3" },
            { "0_03_00329", "Ice Cream Truck - Coin on Upper Grassy Area #4" },
            { "0_03_00325", "Ice Cream Truck - Coin on Upper Grassy Area #5" },
            { "0_03_00322", "Ice Cream Truck - Coin on Upper Grassy Area #6" },
            { "0_03_00331", "Ice Cream Truck - Coin on Upper Grassy Area #7" },
            { "0_03_00328", "Ice Cream Truck - Coin on Upper Grassy Area #8" },
            { "0_03_00324", "Ice Cream Truck - Coin on Upper Grassy Area #9" },
            { "0_03_00321", "Ice Cream Truck - Coin on Upper Grassy Area #10" },
            { "0_03_00327", "Ice Cream Truck - Coin on Upper Grassy Area #11" },
            { "0_03_00323", "Ice Cream Truck - Coin on Upper Grassy Area #12" },
            { "0_03_00338", "Ice Cream Truck - Coin Circling Upper Gear #1" },
            { "0_03_00336", "Ice Cream Truck - Coin Circling Upper Gear #2" },
            { "0_03_00333", "Ice Cream Truck - Coin Circling Upper Gear #3" },
            { "0_03_00334", "Ice Cream Truck - Coin Circling Upper Gear #4" },
            { "0_03_00335", "Ice Cream Truck - Coin Circling Upper Gear #5" },
            { "0_03_00337", "Ice Cream Truck - Coin Circling Upper Gear #6" },
            { "0_03_00340", "Ice Cream Truck - Coin Circling Upper Gear #7" },
            { "0_03_00342", "Ice Cream Truck - Coin Circling Upper Gear #8" },
            { "0_03_00345", "Ice Cream Truck - Coin Circling Upper Gear #9" },
            { "0_03_00344", "Ice Cream Truck - Coin Circling Upper Gear #10" },
            { "0_03_00343", "Ice Cream Truck - Coin Circling Upper Gear #11" },
            { "0_03_00341", "Ice Cream Truck - Coin Circling Upper Gear #12" },
            { "0_01_00021", "Ice Cream Truck - Gear - Upper Path" },
        };

        [Description("Pizza Oven - Entrance")]
        public static Dictionary<string, string> HubPizzaOven = new()
        {
            // Special Rules
            { "0_01_00004", "Pizza Oven - Gear" },      // Region Pizza Oven & B1 & (J1 | EX1)
        };

        [Description("Pizza Oven - Pillar")]
        public static Dictionary<string, string> HubPizzaOvenPillar = new()
        {
            { "0_03_00739", "Pizza Oven - Coin on Top of Pillar #1" },
            { "0_03_00738", "Pizza Oven - Coin on Top of Pillar #2" },
            { "0_03_00741", "Pizza Oven - Coin on Top of Pillar #3" },
            { "0_03_00733", "Pizza Oven - Coin on Top of Pillar #4" },
            { "0_03_00736", "Pizza Oven - Coin on Top of Pillar #5" },
            { "0_03_00735", "Pizza Oven - Coin on Top of Pillar #6" },
            { "0_03_00734", "Pizza Oven - Coin Bag on Top of Pillar #1" },
            { "0_03_00740", "Pizza Oven - Coin Bag on Top of Pillar #2" },
            { "0_03_00737", "Pizza Oven - Chest on Top of Pillar" },
        };

        [Description("Morio's Lab - Ground Floor Golden Propeller")]
        public static Dictionary<string, string> MoriosLabGroundFloorGoldenPropeller = new()
        {
            { string.Empty, nameof(MoriosLabGroundFloorGoldenPropeller) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Ground Floor")]
        public static Dictionary<string, string> MoriosLabGroundFloor = new()
        {
            { "0_01_00000", "Morio's Lab - Gear - From Morio" },
            { "0_03_00064", "Morio's Lab - Coin Near Entrance #1" },
            { "0_03_00096", "Morio's Lab - Coin Near Entrance #2" },
            { "0_03_00097", "Morio's Lab - Coin Near Entrance #3" },
            { "0_03_00116", "Morio's Lab - Coin Near Entrance #4" },
            { "0_03_00119", "Morio's Lab - Coin Near Entrance #5" },
            { "0_03_00120", "Morio's Lab - Coin Near Entrance #6" },
            { "0_01_00026", "Morio's Lab - Gear - Entrance Alcove" },
            { "0_03_00253", "Morio's Lab - Coin Near Entrance #7" },
            { "0_03_00252", "Morio's Lab - Coin Near Entrance #8" },
            { "0_03_00301", "Morio's Lab - Coin Near Entrance #9" },
            { "0_03_00320", "Morio's Lab - Coin Near Entrance #10" },
            { "0_03_00398", "Morio's Lab - Coin Near Entrance #11" },
            { "0_03_00445", "Morio's Lab - Coin Near Entrance #12" },
            { "0_03_00444", "Morio's Lab - Coin Near Entrance #13" },
            { "0_03_00443", "Morio's Lab - Coin Near Entrance #14" },
            { "0_03_00442", "Morio's Lab - Coin Near Entrance #15" },
            { "0_03_00441", "Morio's Lab - Coin Near Entrance #16" },
            { "0_03_00440", "Morio's Lab - Coin Near Entrance #17" },
            { "0_03_00439", "Morio's Lab - Coin Near Entrance #18" },
            { "0_01_00025", "Morio's Lab - Gear - Fall off Ramp" },
        };

        [Description("Morio's Wardrobe")]
        public static Dictionary<string, string> MoriosWardrobe = new()
        {
            { "0_03_00069", "Morio's Wardrobe - Coin #1" },
            { "0_03_00068", "Morio's Wardrobe - Coin #2" },
            { "0_03_00067", "Morio's Wardrobe - Coin #3" },
            { "0_03_00066", "Morio's Wardrobe - Coin #4" },
            { "0_03_00065", "Morio's Wardrobe - Coin #5" },
        };

        [Description("Morio's Lab - Ground Floor First Wrench")]
        public static Dictionary<string, string> MoriosLabGroundFloorFirstWrench = new()
        {
            { "0_03_00603", "Morio's Lab - Coin on Ground Floor Wrench #1" },
            { "0_03_00602", "Morio's Lab - Coin on Ground Floor Wrench #2" },
            { "0_03_00601", "Morio's Lab - Coin on Ground Floor Wrench #3" },
            { "0_03_00600", "Morio's Lab - Coin on Ground Floor Wrench #4" },
            { "0_03_00599", "Morio's Lab - Coin on Ground Floor Wrench #5" },
        };

        [Description("Morio's Lab - Ground Floor Second Wrench")]
        public static Dictionary<string, string> MoriosLabGroundFloorSecondWrench = new()
        {
            { "0_03_00618", "Morio's Lab - Coin on Ground Floor Wrench #6" },
            { "0_03_00617", "Morio's Lab - Coin on Ground Floor Wrench #7" },
            { "0_03_00616", "Morio's Lab - Coin on Ground Floor Wrench #8" },
            { "0_03_00615", "Morio's Lab - Coin on Ground Floor Wrench #9" },
            { "0_03_00614", "Morio's Lab - Coin on Ground Floor Wrench #10" },
        };

        [Description("Morio's Lab - Ground Floor Lowest Bolt")]
        public static Dictionary<string, string> MoriosLabGroundFloorLowestBolt = new()
        {
            { "0_03_00632", "Morio's Lab - Coin on Bolts Above Ground Floor #1" },
        };

        [Description("Morio's Lab - Ground Floor Bolts")]
        public static Dictionary<string, string> MoriosLabGroundFloorBolts = new()
        {
            { "0_03_00649", "Morio's Lab - Coin on Bolts Above Ground Floor #2" },
            { "0_03_00663", "Morio's Lab - Coin Bag in Nut Above Ground Floor #1" },
            { "0_03_00648", "Morio's Lab - Coin Bag in Nut Above Ground Floor #2" },
            { "0_03_00631", "Morio's Lab - Coin Bag in Nut Above Ground Floor #3" },
        };

        [Description("Morio's Lab - Alcove Above Arcade Panik")]
        public static Dictionary<string, string> MoriosLabGroundFloorArcadeGearAlcove = new()
        {
            { "0_01_00027", "Morio's Lab - Gear - Alcove Above Arcade Panik Portal" },
        };

        [Description("Morio's Lab - Ground Floor Orange Blocks")]
        public static Dictionary<string, string> MoriosLabGroundFloorOrangeBlocks = new()
        {
            { string.Empty, nameof(MoriosLabGroundFloorOrangeBlocks) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Bunny Ledge")]
        public static Dictionary<string, string> MoriosLabBunnyLedge = new()
        {
            { "0_02_00000", "Morio's Lab - Bunny - Ledge Above Ground Floor" },         // Region Morio's Lab Ground Floor Bolts & (J1 | (EX1 & B1)) | Region Morio's Lab Final Floor High Pipes
        };

        [Description("Morio's Lab - Second Floor")]
        public static Dictionary<string, string> MoriosLabSecondFloor = new()
        {
            { "0_03_00433", "Morio's Lab - Coin on Second Floor #1" },
            { "0_03_00435", "Morio's Lab - Coin on Second Floor #2" },
            { "0_03_00436", "Morio's Lab - Coin on Second Floor #3" },
            { "0_03_00437", "Morio's Lab - Coin on Second Floor #4" },
            { "0_03_00438", "Morio's Lab - Coin on Second Floor #5" },
        };

        [Description("Morio's Lab - Psycho Taxi Arcade Machine Area")]
        public static Dictionary<string, string> MoriosLabPsychoTaxi = new()
        {
            { string.Empty, nameof(MoriosLabPsychoTaxi) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Second Floor Above Demo Wall")]
        public static Dictionary<string, string> MoriosLabSecondFloorAboveDemoWall = new()
        {
            { string.Empty, nameof(MoriosLabSecondFloorAboveDemoWall) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Second Floor After Demo Wall")]
        public static Dictionary<string, string> MoriosLabSecondFloorAfterDemoWall = new()
        {
            { "0_03_00434", "Morio's Lab - Coin on Second Floor After Pizza Time Portal #1" },
            { "0_03_00432", "Morio's Lab - Coin on Second Floor After Pizza Time Portal #2" },
            // Special Rules
            { "0_03_00431", "Morio's Lab - Coin on Second Floor After Pizza Time Portal #3" },  // Region Morio's Lab Second Floor After Demo Wall & (X1 | FGU)
        };

        [Description("Morio's Lab - Second Floor True Demo Wall")]
        public static Dictionary<string, string> MoriosLabSecondFloorTrueDemoWall = new()
        {
            { string.Empty, nameof(MoriosLabSecondFloorTrueDemoWall) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Second Floor Inside True Demo Wall")]
        public static Dictionary<string, string> MoriosLabSecondFloorInTrueDemoWall = new()
        {
            { "0_03_00430", "Morio's Lab - Coin on Second Floor After Pizza Time Portal #4" },
            { "0_03_00429", "Morio's Lab - Coin on Second Floor After Pizza Time Portal #5" },
            { "0_03_00428", "Morio's Lab - Coin Bag on Second Floor" },
        };

        [Description("Morio's Lab - Second Floor After True Demo Wall")]
        public static Dictionary<string, string> MoriosLabSecondFloorAfterTrueDemoWall = new()
        {
            { "0_03_00475", "Morio's Lab - Coin on Second to Third Floor Stairway #1" },
            { "0_03_00477", "Morio's Lab - Coin on Second to Third Floor Stairway #2" },
            { "0_03_00549", "Morio's Lab - Coin on Second to Third Floor Stairway #3" },
            { "0_03_00551", "Morio's Lab - Coin on Second to Third Floor Stairway #4" },
            { "0_03_00476", "Morio's Lab - Coin Bag on Second to Third Floor Stairway #1" },
            { "0_03_00550", "Morio's Lab - Coin Bag on Second to Third Floor Stairway #2" },
        };

        [Description("Morio's Lab - Second Floor Falling from Shortcut Pipe")]
        public static Dictionary<string, string> MoriosLabSecondFloorShortcutPipeFalling = new()
        {
            { string.Empty, nameof(MoriosLabSecondFloorShortcutPipeFalling) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Second Floor Access to Shortcut Pipe")]
        public static Dictionary<string, string> MoriosLabSecondFloorShortcutPipe = new()
        {
            { string.Empty, nameof(MoriosLabSecondFloorShortcutPipe) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Path to Morio's Room")]
        public static Dictionary<string, string> MoriosLabPathToMoriosRoom = new()
        {
            { "0_03_00552", "Morio's Lab - Coin on Ledge Under Superboost PICI #1" },
            { "0_03_00553", "Morio's Lab - Coin on Ledge Under Superboost PICI #2" },
            { "0_03_00554", "Morio's Lab - Coin on Ledge Under Superboost PICI #3" },
            { "0_03_00693", "Morio's Lab - Coin on Ledge Near Superboost PICI #1" },
            { "0_03_00692", "Morio's Lab - Coin on Ledge Near Superboost PICI #2" },
            { "0_03_00691", "Morio's Lab - Coin on Ledge Near Superboost PICI #3" },
            { "0_03_00690", "Morio's Lab - Coin on Ledge Near Superboost PICI #4" },
            { "0_03_00689", "Morio's Lab - Coin on Ledge Near Superboost PICI #5" },
            { "0_03_00669", "Morio's Lab - Coin on Corner Ledge Towards Morio's Room #1" },
            { "0_03_00670", "Morio's Lab - Coin on Corner Ledge Towards Morio's Room #2" },
            { "0_03_00671", "Morio's Lab - Coin on Corner Ledge Towards Morio's Room #3" },
            { "0_03_00673", "Morio's Lab - Coin on Corner Ledge Towards Morio's Room #4" },
            { "0_03_00672", "Morio's Lab - Coin on Corner Ledge Towards Morio's Room #5" },
            { "0_03_00676", "Morio's Lab - Coin on Corner Ledge Towards Morio's Room #6" },
            { "0_03_00674", "Morio's Lab - Coin on Corner Ledge Towards Morio's Room #7" },
            { "0_03_00679", "Morio's Lab - Coin on Corner Ledge Towards Morio's Room #8" },
            { "0_03_00678", "Morio's Lab - Coin on Corner Ledge Towards Morio's Room #9" },
            { "0_03_00677", "Morio's Lab - Coin on Corner Ledge Towards Morio's Room #10" },
            { "0_03_00680", "Morio's Lab - Coin on Corner Ledge Towards Morio's Room #11" },
            { "0_03_00694", "Morio's Lab - Coin on Corner Ledge Towards Morio's Room #12" },
            { "0_03_00675", "Morio's Lab - Coin Bag on Corner Ledge Towards Morio's Room" },
        };

        [Description("Morio's Lab - Outside Morio's Room")]
        public static Dictionary<string, string> MoriosLabMoriosRoomOutside = new()
        {
            { "0_03_00747", "Morio's Lab - Coin Near Morio's Room #1" },
            { "0_03_00746", "Morio's Lab - Coin Near Morio's Room #2" },
            { "0_03_00745", "Morio's Lab - Coin Near Morio's Room #3" },
            { "0_03_00744", "Morio's Lab - Coin Near Morio's Room #4" },
            { "0_03_00743", "Morio's Lab - Coin Near Morio's Room #5" },
        };

        [Description("Morio's Lab - Inside Morio's Room")]
        public static Dictionary<string, string> MoriosLabMoriosRoomInside = new()
        {
            { string.Empty, nameof(MoriosLabMoriosRoomInside) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Inside Morio's Room Jump")]
        public static Dictionary<string, string> MoriosLabMoriosRoomInsideJump = new()
        {
            { "0_03_00748", "Morio's Lab - Coin in Morio's Room #1" },
            { "0_03_00751", "Morio's Lab - Coin in Morio's Room #2" },
            { "0_03_00753", "Morio's Lab - Coin in Morio's Room #3" },
            { "0_03_00754", "Morio's Lab - Coin Bag in Morio's Room #1" },
            { "0_03_00752", "Morio's Lab - Coin Bag in Morio's Room #2" },
            { "0_01_00016", "Morio's Lab - Gear - Morio's Room" },
        };

        [Description("Morio's Lab - Third Floor")]
        public static Dictionary<string, string> MoriosLabThirdFloor = new()
        {
            { "0_03_00580", "Morio's Lab - Coin on Second to Third Floor Stairway #5" },
            { "0_03_00582", "Morio's Lab - Coin on Second to Third Floor Stairway #6" },
            { "0_03_00581", "Morio's Lab - Chest on Second to Third Floor Stairway" },
            { "0_09_00080", "Morio's Lab - Checkpoint Before Spikes" },
        };

        [Description("Morio's Lab - Third Floor Wrenches Lower")]
        public static Dictionary<string, string> MoriosLabThirdFloorWrenchesLower = new()
        {
            { "0_03_00650", "Morio's Lab - Coin on Third Floor Wrenches #1" },
            { "0_03_00651", "Morio's Lab - Coin on Third Floor Wrenches #2" },
            { "0_03_00652", "Morio's Lab - Coin on Third Floor Wrenches #3" },
            { "0_03_00653", "Morio's Lab - Coin on Third Floor Wrenches #4" },
            { "0_03_00654", "Morio's Lab - Coin on Third Floor Wrenches #5" },
        };


        [Description("Morio's Lab - Third Floor Wrenches Middle")]
        public static Dictionary<string, string> MoriosLabThirdFloorWrenchesMiddle = new()
        {
            { "0_03_00664", "Morio's Lab - Coin on Third Floor Wrenches #6" },
            { "0_03_00666", "Morio's Lab - Coin on Third Floor Wrenches #7" },
            { "0_03_00668", "Morio's Lab - Coin on Third Floor Wrenches #8" },
            { "0_03_00667", "Morio's Lab - Coin on Third Floor Wrenches #9" },
            { "0_03_00665", "Morio's Lab - Coin on Third Floor Wrenches #10" },
        };

        [Description("Morio's Lab - Third Floor Wrenches Upper In True Demo Wall")]
        public static Dictionary<string, string> MoriosLabThirdFloorWrenchesUpperInTrueDemoWall = new()
        {
            { "0_03_00685", "Morio's Lab - Coin on Third Floor Wrenches #11" },
            { "0_03_00687", "Morio's Lab - Coin on Third Floor Wrenches #12" },
            { "0_03_00686", "Morio's Lab - Coin on Third Floor Wrenches #13" },
            { "0_03_00684", "Morio's Lab - Coin on Third Floor Wrenches #14" },
        };

        [Description("Morio's Lab - Third Floor Wrenches Upper")]
        public static Dictionary<string, string> MoriosLabThirdFloorWrenchesUpper = new()
        {
            { "0_03_00683", "Morio's Lab - Coin on Third Floor Wrenches #15" },
        };

        [Description("Morio's Lab - Third Floor Gear Wrench")]
        public static Dictionary<string, string> MoriosLabThirdFloorGearWrench = new()
        {
            { "0_01_00024", "Morio's Lab - Gear - Third Floor Wrenches" },
        };

        [Description("Morio's Lab - Fourth Floor")]
        public static Dictionary<string, string> MoriosLabFourthFloor = new()
        {
            { string.Empty, nameof(MoriosLabFourthFloor) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Fourth Floor Spiky Cliffs")]
        public static Dictionary<string, string> MoriosLabFourthFloorSpikyCliffs = new()
        {
            { "0_01_00019", "Morio's Lab - Gear - On Spiky Cliffs" },
        };

        [Description("Morio's Lab - Fourth Floor Spiky Bunny Alcove")]
        public static Dictionary<string, string> MoriosLabFourthFloorSpikyBunnyAlcove = new()
        {
            { "0_03_00789", "Morio's Lab - Coin Bag in Spiky Alcove" },
            { "0_02_00001", "Morio's Lab - Bunny - In Spiky Alcove" },
        };

        [Description("Morio's Lab - Ledge Above Maurizio's City Portal")]
        public static Dictionary<string, string> MoriosLabLedgeAboveMauriziosCity = new()
        {
            { "0_03_00793", "Morio's Lab - Coin Bag Above Maurizio's City Portal" },    // (Region Morio's Lab Fourth Floor & J2) | (Region Morio's Lab Fifth Floor Ruined Observatory Area & J1 & Password)
        };

        [Description("Morio's Lab - Fifth Floor Crash Test Area")]
        public static Dictionary<string, string> MoriosLabFifthFloorCrashTestArea = new()
        {
            { "0_03_00761", "Morio's Lab - Coin Near Crash Test Portal #1" },
            { "0_03_00760", "Morio's Lab - Coin Near Crash Test Portal #2" },
            { "0_03_00759", "Morio's Lab - Coin Near Crash Test Portal #3" },
            { "0_03_00758", "Morio's Lab - Coin Near Crash Test Portal #4" },
            { "0_03_00757", "Morio's Lab - Coin Near Crash Test Portal #5" },
            { "0_03_00716", "Morio's Lab - Coin in Orange Block Shortcut Tunnel #1" },
            { "0_03_00717", "Morio's Lab - Coin in Orange Block Shortcut Tunnel #2" },
            { "0_03_00718", "Morio's Lab - Coin in Orange Block Shortcut Tunnel #3" },
            { "0_03_00719", "Morio's Lab - Coin in Orange Block Shortcut Tunnel #4" },
            { "0_03_00720", "Morio's Lab - Coin in Orange Block Shortcut Tunnel #5" },
            { "0_03_00722", "Morio's Lab - Coin in Orange Block Shortcut Tunnel #6" },
            { "0_03_00723", "Morio's Lab - Coin in Orange Block Shortcut Tunnel #7" },
            { "0_03_00724", "Morio's Lab - Coin in Orange Block Shortcut Tunnel #8" },
            { "0_03_00725", "Morio's Lab - Coin in Orange Block Shortcut Tunnel #9" },
            { "0_03_00726", "Morio's Lab - Coin in Orange Block Shortcut Tunnel #10" },
            { "0_03_00727", "Morio's Lab - Coin in Orange Block Shortcut Tunnel #11" },
            { "0_03_00728", "Morio's Lab - Coin in Orange Block Shortcut Tunnel #12" },
            { "0_03_00729", "Morio's Lab - Coin in Orange Block Shortcut Tunnel #13" },
            { "0_03_00730", "Morio's Lab - Coin in Orange Block Shortcut Tunnel #14" },
            { "0_03_00731", "Morio's Lab - Coin in Orange Block Shortcut Tunnel #15" },
            { "0_03_00721", "Morio's Lab - Coin Bag in Orange Block Shortcut Tunnel" }
        };

        [Description("Morio's Lab - Fifth Floor Morio's Mind Area")]
        public static Dictionary<string, string> MoriosLabFifthFloorMoriosMindArea = new()
        {
            { string.Empty, nameof(MoriosLabFifthFloorMoriosMindArea) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Dream Machine")]
        public static Dictionary<string, string> MoriosLabFifthFloorDreamMachine = new()
        {
            { string.Empty, nameof(MoriosLabFifthFloorDreamMachine) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Fifth Floor Ruined Observatory Area")]
        public static Dictionary<string, string> MoriosLabFifthFloorRuinedObservatoryArea = new()
        {
            { string.Empty, nameof(MoriosLabFifthFloorRuinedObservatoryArea) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Fifth Floor Golden Propeller")]
        public static Dictionary<string, string> MoriosLabFifthFloorGoldenPropeller = new()
        {
            { string.Empty, nameof(MoriosLabFifthFloorGoldenPropeller) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Middle Floors 3 Golden Propellers")]
        public static Dictionary<string, string> MoriosLabMiddleFloorsGoldenPropeller = new()
        {
            { string.Empty, nameof(MoriosLabMiddleFloorsGoldenPropeller) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Middle Floors 2 Golden Propellers")]
        public static Dictionary<string, string> MoriosLabMiddleFloorsGoldenPropellerTwo = new()
        {
            { string.Empty, nameof(MoriosLabMiddleFloorsGoldenPropellerTwo) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Fifth Floor Inside Shortcut Pipe")]
        public static Dictionary<string, string> MoriosLabFifthFloorShortcutPipe = new()
        {
            { string.Empty, nameof(MoriosLabFifthFloorShortcutPipe) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Ledge Above Ruined Observatory Portal")]
        public static Dictionary<string, string> MoriosLabFifthFloorLowerLedge = new()
        {
            { "0_03_00833", "Morio's Lab - Coin on Ledge Above Ruined Observatory Portal #1" },
            { "0_03_00832", "Morio's Lab - Coin on Ledge Above Ruined Observatory Portal #2" },
            { "0_03_00831", "Morio's Lab - Coin on Ledge Above Ruined Observatory Portal #3" },
            { "0_03_00830", "Morio's Lab - Coin on Ledge Above Ruined Observatory Portal #4" },
            { "0_03_00829", "Morio's Lab - Coin on Ledge Above Ruined Observatory Portal #5" },
            { "0_03_00828", "Morio's Lab - Coin on Ledge Above Ruined Observatory Portal #6" },
            { "0_03_00827", "Morio's Lab - Coin on Ledge Above Ruined Observatory Portal #7" },
            { "0_03_00826", "Morio's Lab - Coin on Ledge Above Ruined Observatory Portal #8" },
            { "0_03_00825", "Morio's Lab - Coin on Ledge Above Ruined Observatory Portal #9" },
            { "0_03_00824", "Morio's Lab - Coin on Ledge Above Ruined Observatory Portal #10" },
            { "0_03_00823", "Morio's Lab - Coin on Ledge Above Ruined Observatory Portal #11" },
            { "0_03_00822", "Morio's Lab - Coin on Ledge Above Ruined Observatory Portal #12" },
            { "0_03_00821", "Morio's Lab - Coin on Ledge Above Ruined Observatory Portal #13" },
            { "0_03_00820", "Morio's Lab - Coin on Ledge Above Ruined Observatory Portal #14" },
            { "0_03_00816", "Morio's Lab - Coin on Ledge Above Ruined Observatory Portal #15" },
            { "0_03_00812", "Morio's Lab - Coin Bag on Ledge Above Ruined Observatory Portal" },
            { "0_03_00819", "Morio's Lab - Coin on Pillar Near Ledge Above Ruined Observatory Portal #1" },
            { "0_03_00815", "Morio's Lab - Coin on Pillar Near Ledge Above Ruined Observatory Portal #2" },
            { "0_03_00811", "Morio's Lab - Coin on Pillar Near Ledge Above Ruined Observatory Portal #3" },
            { "0_03_00818", "Morio's Lab - Coin on Pillar Near Ledge Above Ruined Observatory Portal #4" },
            { "0_03_00814", "Morio's Lab - Coin on Pillar Near Ledge Above Ruined Observatory Portal #5" },
            { "0_03_00810", "Morio's Lab - Coin on Pillar Near Ledge Above Ruined Observatory Portal #6" },
            { "0_03_00817", "Morio's Lab - Coin on Pillar Near Ledge Above Ruined Observatory Portal #7" },
            { "0_03_00813", "Morio's Lab - Coin on Pillar Near Ledge Above Ruined Observatory Portal #8" },
            { "0_03_00809", "Morio's Lab - Coin on Pillar Near Ledge Above Ruined Observatory Portal #9" },
        };

        [Description("Morio's Lab - Ledge Below Tosla HQ Portal")]
        public static Dictionary<string, string> MoriosLabFifthToSixthFloorStair = new()
        {
            { "0_03_00851", "Morio's Lab - Coin Bag on Ledge Below Tosla HQ Portal #1" },
            { "0_03_00852", "Morio's Lab - Coin Bag on Ledge Below Tosla HQ Portal #2" },
            { "0_03_00853", "Morio's Lab - Coin Bag on Ledge Below Tosla HQ Portal #3" },
        };

        [Description("Morio's Lab - Fifth Floor Low Pillars")]
        public static Dictionary<string, string> MoriosLabFifthFloorLowPillars = new()
        {
            { "0_03_00840", "Morio's Lab - Coin on Medium Pillar Above Ruined Observatory Portal #1" },
            { "0_03_00843", "Morio's Lab - Coin on Medium Pillar Above Ruined Observatory Portal #2" },
            { "0_03_00841", "Morio's Lab - Coin on Medium Pillar Above Ruined Observatory Portal #3" },
            { "0_03_00844", "Morio's Lab - Coin on Medium Pillar Above Ruined Observatory Portal #4" },
            { "0_03_00842", "Morio's Lab - Chest on Medium Pillar Above Ruined Observatory Portal" },
        };

        [Description("Morio's Lab - Fifth Floor High Pillars")]
        public static Dictionary<string, string> MoriosLabFifthFloorHighPillars = new()
        {
            { "0_03_00855", "Morio's Lab - Coin on High Pillar Above Ruined Observatory Portal #1" },
            { "0_03_00858", "Morio's Lab - Coin on High Pillar Above Ruined Observatory Portal #2" },
            { "0_03_00857", "Morio's Lab - Coin on High Pillar Above Ruined Observatory Portal #3" },
            { "0_03_00856", "Morio's Lab - Coin on High Pillar Above Ruined Observatory Portal #4" },
            { "0_03_00859", "Morio's Lab - Coin on High Pillar Above Ruined Observatory Portal #5" },
            { "0_03_00835", "Morio's Lab - Coin on Pillar Attached to Wall Above Ruined Observatory Portal #1" },
            { "0_03_00838", "Morio's Lab - Coin on Pillar Attached to Wall Above Ruined Observatory Portal #2" },
            { "0_03_00839", "Morio's Lab - Coin on Pillar Attached to Wall Above Ruined Observatory Portal #3" },
            { "0_03_00836", "Morio's Lab - Coin on Pillar Attached to Wall Above Ruined Observatory Portal #4" },
        };

        [Description("Morio's Lab - Final Floor")]
        public static Dictionary<string, string> MoriosLabFinalFloor = new()
        {
            { string.Empty, nameof(MoriosLabFinalFloor) + " - !PLACEHOLDER!" }
        };

        [Description("Morio's Lab - Final Floor Pipes")]
        public static Dictionary<string, string> MoriosLabFinalFloorPipes = new()
        {
            { "0_03_00860", "Morio's Lab - Coin Bag on Pipes on Final Floor #1" },
            { "0_03_00861", "Morio's Lab - Coin Bag on Pipes on Final Floor #2" },
            { "0_03_00862", "Morio's Lab - Chest on Pipes on Final Floor #1" },
            { "0_03_00863", "Morio's Lab - Chest on Pipes on Final Floor #2" },
        };

        [Description("Morio's Lab - Final Floor Bunny Shortcut Upper")]
        public static Dictionary<string, string> MoriosLabFinalFloorBunnyShortcutUpper = new()
        {
            { "0_02_00002", "Morio's Lab - Bunny - Shortcut from Final Floor" },
        };

        [Description("Morio's Lab - Final Floor Bunny Shortcut Lower")]
        public static Dictionary<string, string> MoriosLabFinalFloorBunnyShortcutLower = new()
        {
            { "0_03_00845", "Morio's Lab - Coin in Shortcut from Final Floor #1" },
            { "0_03_00846", "Morio's Lab - Coin in Shortcut from Final Floor #2" },
            { "0_03_00847", "Morio's Lab - Coin in Shortcut from Final Floor #3" },
            { "0_03_00848", "Morio's Lab - Coin in Shortcut from Final Floor #4" },
            { "0_03_00849", "Morio's Lab - Coin in Shortcut from Final Floor #5" },
        };

        [Description("Morio's Lab - Final Floor Catwalk")]
        public static Dictionary<string, string> MoriosLabFinalFloorCatwalk = new()
        {
            { "0_03_00867", "Morio's Lab - Coin on Catwalk Above Tosla HQ Portal #1" },
            { "0_03_00868", "Morio's Lab - Coin on Catwalk Above Tosla HQ Portal #2" },
            { "0_03_00869", "Morio's Lab - Coin on Catwalk Above Tosla HQ Portal #3" },
            { "0_03_00873", "Morio's Lab - Coin on Catwalk Above Tosla HQ Portal #4" },
            { "0_03_00874", "Morio's Lab - Coin on Catwalk Above Tosla HQ Portal #5" },
            { "0_03_00875", "Morio's Lab - Coin on Catwalk Above Tosla HQ Portal #6" },
            { "0_03_00870", "Morio's Lab - Coin Bag on Catwalk Above Tosla HQ Portal #1" },
            { "0_03_00871", "Morio's Lab - Coin Bag on Catwalk Above Tosla HQ Portal #2" },
            { "0_03_00872", "Morio's Lab - Coin Bag on Catwalk Above Tosla HQ Portal #3" },
        };

        [Description("Morio's Lab - Out-of-Bounds (EXPERTS ONLY)")]
        public static Dictionary<string, string> MoriosLabOutOfBounds = new()
        {
            { string.Empty, nameof(MoriosLabOutOfBounds) + " - !PLACEHOLDER!" }
        };

        [Description("Hub - Special Rules")]
        public static Dictionary<string, string> HubSpecialRules = new()
        {
            { "Granny's Island - Safe on Ocean Pillar", "B2 | B1 & X3/GP | X2+J1 & X3/B1" },
            { "Granny's Island - Safe on Granny's Statue", "J2 | J1/B1 & X2/GP | X1+B1+J1 | B2 & X1/J1 | X2+GP" },
            { "Granny's Island - Coin Bag on Pillar Towards Sewer", "X2/B1/GP" },
            { "Granny's Island - Gear - Oil Pump", "SP | X2" },
            { "Granny's Island - Gear - Inside Spin Blocks", "X3/SP" },
            { "Granny's Island - Gear - In the Clouds", "B1 & GP/J1 | X2+J1 | X3+B1" },
            { "Granny's Island - Gear - High Pillar by Lab", "X2/J1/GP" },
            { "Granny's Island - Coin Bag on Brown Cliffside Cabin", "X1/J1/GP" },
            { "Granny's Island - Coin Bag on Green Cliffside Cabin", "X1/J1/GP" },
            { "Pizza Oven - Gear", "B1 & X1/J1 | X2+NSAR+GP+J1 | X3+J1" },
            { "Morio's Lab - Coin on Second Floor After Pizza Time Portal #3", "X1+B1 | FGU" },
            { "Ice Cream Truck - Gear - Lower Path in Bomb Block", $"X1/J1 | {{{GetDescription(nameof(HubIceCreamTruckHighGround))}}}" },
        };

        #endregion

        #region Morio's Island

        [Description("Morio's Island - Starting Area")]
        public static Dictionary<string, string> MoriosIslandStartingArea = new()
        {
            { "3_03_00094", "Morio's Island - Coin in Starting Area Arrow #1" },
            { "3_03_00095", "Morio's Island - Coin in Starting Area Arrow #2" },
            { "3_03_00097", "Morio's Island - Coin in Starting Area Arrow #3" },
            { "3_03_00098", "Morio's Island - Coin in Starting Area Arrow #4" },
            { "3_03_00109", "Morio's Island - Coin in Starting Area Arrow #5" },
            { "3_03_00112", "Morio's Island - Coin in Starting Area Arrow #6" },
            { "3_03_00114", "Morio's Island - Coin in Starting Area Arrow #7" },
            { "3_03_00110", "Morio's Island - Coin in Starting Area Arrow #8" },
            { "3_03_00113", "Morio's Island - Coin in Starting Area Arrow #9" },
            { "3_03_00111", "Morio's Island - Coin in Starting Area Arrow #10" },
            { "3_03_00108", "Morio's Island - Coin in Starting Area Arrow #11" },
            { "3_03_00157", "Morio's Island - Coin in Starting Area Back Row #1" },
            { "3_03_00158", "Morio's Island - Coin in Starting Area Back Row #2" },
            { "3_03_00159", "Morio's Island - Coin in Starting Area Back Row #3" },
            { "3_03_00160", "Morio's Island - Coin in Starting Area Back Row #4" },
            { "3_03_00161", "Morio's Island - Coin in Starting Area Back Row #5" },
            { "3_03_00175", "Morio's Island - Coin in Starting Area Left Triangle #1" },
            { "3_03_00177", "Morio's Island - Coin in Starting Area Left Triangle #2" },
            { "3_03_00179", "Morio's Island - Coin in Starting Area Left Triangle #3" },
            { "3_03_00182", "Morio's Island - Coin in Starting Area Left Triangle #4" },
            { "3_03_00189", "Morio's Island - Coin in Starting Area Left Triangle #5" },
            { "3_03_00174", "Morio's Island - Coin in Starting Area Right Triangle #1" },
            { "3_03_00176", "Morio's Island - Coin in Starting Area Right Triangle #2" },
            { "3_03_00178", "Morio's Island - Coin in Starting Area Right Triangle #3" },
            { "3_03_00181", "Morio's Island - Coin in Starting Area Right Triangle #4" },
            { "3_03_00188", "Morio's Island - Coin in Starting Area Right Triangle #5" },
            { "3_03_00116", "Morio's Island - Coin in Starting Area Forward Row #1" },
            { "3_03_00117", "Morio's Island - Coin in Starting Area Forward Row #2" },
            { "3_03_00118", "Morio's Island - Coin in Starting Area Forward Row #3" },
            { "3_03_00119", "Morio's Island - Coin in Starting Area Forward Row #4" },
            { "3_03_00120", "Morio's Island - Coin in Starting Area Forward Row #5" },
            { "3_03_00124", "Morio's Island - Coin in Starting Area Forward Row #6" },
            { "3_03_00125", "Morio's Island - Coin in Starting Area Forward Row #7" },
            { "3_03_00126", "Morio's Island - Coin in Starting Area Forward Row #8" },
            { "3_03_00127", "Morio's Island - Coin in Starting Area Forward Row #9" },
            //{ "0_08_00001", "Morio's Island - Talk to Morio" },
        };

        [Description("Morio's Island - First Hurdle")]
        public static Dictionary<string, string> MoriosIslandFirstHurdle = new()
        {
            { "3_03_00063", "Morio's Island - Coin in Row Before First Checkpoint #1" },
            { "3_03_00064", "Morio's Island - Coin in Row Before First Checkpoint #2" },
            { "3_03_00065", "Morio's Island - Coin in Row Before First Checkpoint #3" },
            { "3_09_01175", "Morio's Island - Checkpoint After First Hurdle" },
            { "3_03_00066", "Morio's Island - Coin on First Hurdle Ramp #1" },
            { "3_03_00067", "Morio's Island - Coin on First Hurdle Ramp #2" },
            { "3_03_00142", "Morio's Island - Coin on First Hurdle Ramp #3" },
            { "3_03_00146", "Morio's Island - Coin on First Hurdle Ramp #4" },
            { "3_03_00203", "Morio's Island - Coin on First Hurdle Ramp #5" },
            { "3_21_00001", "Morio's Island - Cheese Behind First Hurdle Ramp" },
            { "3_03_00046", "Morio's Island - Coin Behind First Hurdle Ramp Left #1" },
            { "3_03_00048", "Morio's Island - Coin Behind First Hurdle Ramp Left #2" },
            { "3_03_00050", "Morio's Island - Coin Behind First Hurdle Ramp Left #3" },
            { "3_03_00052", "Morio's Island - Coin Behind First Hurdle Ramp Left #4" },
            { "3_03_00056", "Morio's Island - Coin Behind First Hurdle Ramp Left #5" },
            { "3_03_00055", "Morio's Island - Coin Behind First Hurdle Ramp Left #6" },
            { "3_03_00045", "Morio's Island - Coin Behind First Hurdle Ramp Right #1" },
            { "3_03_00047", "Morio's Island - Coin Behind First Hurdle Ramp Right #2" },
            { "3_03_00049", "Morio's Island - Coin Behind First Hurdle Ramp Right #3" },
            { "3_03_00051", "Morio's Island - Coin Behind First Hurdle Ramp Right #4" },
            { "3_03_00053", "Morio's Island - Coin Behind First Hurdle Ramp Right #5" },
            { "3_03_00054", "Morio's Island - Coin Behind First Hurdle Ramp Right #6" },
        };

        [Description("Morio's Island - Cliffs Above Starting Area")]
        public static Dictionary<string, string> MoriosIslandLedgesAboveStart = new()
        {
            { "3_03_00314", "Morio's Island - Coin in Triangle on Starting Area Left Cliff #1" },
            { "3_03_00318", "Morio's Island - Coin in Triangle on Starting Area Left Cliff #2" },
            { "3_03_00324", "Morio's Island - Coin in Triangle on Starting Area Left Cliff #3" },
            { "3_03_00328", "Morio's Island - Coin in Triangle on Starting Area Left Cliff #4" },
            { "3_03_00330", "Morio's Island - Coin in Triangle on Starting Area Left Cliff #5" },
            { "3_03_00317", "Morio's Island - Coin in Triangle on Starting Area Left Cliff #6" },
            { "3_03_00323", "Morio's Island - Coin in Triangle on Starting Area Left Cliff #7" },
            { "3_03_00327", "Morio's Island - Coin in Triangle on Starting Area Left Cliff #8" },
            { "3_03_00322", "Morio's Island - Coin in Triangle on Starting Area Left Cliff #9" },
            { "3_03_00335", "Morio's Island - Coin in Row on Starting Area Left Cliff #1" },
            { "3_03_00337", "Morio's Island - Coin in Row on Starting Area Left Cliff #2" },
            { "3_03_00339", "Morio's Island - Coin in Row on Starting Area Left Cliff #3" },
            { "3_03_00341", "Morio's Island - Coin in Row on Starting Area Left Cliff #4" },
            { "3_03_00343", "Morio's Island - Coin in Row on Starting Area Left Cliff #5" },
            { "3_03_00345", "Morio's Island - Coin Bag on Starting Area Left Cliff" },
            { "3_03_00313", "Morio's Island - Coin in Triangle on Starting Area Right Cliff #1" },
            { "3_03_00315", "Morio's Island - Coin in Triangle on Starting Area Right Cliff #2" },
            { "3_03_00319", "Morio's Island - Coin in Triangle on Starting Area Right Cliff #3" },
            { "3_03_00325", "Morio's Island - Coin in Triangle on Starting Area Right Cliff #4" },
            { "3_03_00329", "Morio's Island - Coin in Triangle on Starting Area Right Cliff #5" },
            { "3_03_00316", "Morio's Island - Coin in Triangle on Starting Area Right Cliff #6" },
            { "3_03_00320", "Morio's Island - Coin in Triangle on Starting Area Right Cliff #7" },
            { "3_03_00326", "Morio's Island - Coin in Triangle on Starting Area Right Cliff #8" },
            { "3_03_00321", "Morio's Island - Coin in Triangle on Starting Area Right Cliff #9" },
            { "3_03_00334", "Morio's Island - Coin in Row on Starting Area Right Cliff #1" },
            { "3_03_00336", "Morio's Island - Coin in Row on Starting Area Right Cliff #2" },
            { "3_03_00338", "Morio's Island - Coin in Row on Starting Area Right Cliff #3" },
            { "3_03_00340", "Morio's Island - Coin in Row on Starting Area Right Cliff #4" },
            { "3_03_00342", "Morio's Island - Coin in Row on Starting Area Right Cliff #5" },
            { "3_03_00344", "Morio's Island - Coin Bag on Starting Area Right Cliff" },
        };

        [Description("Morio's Island - High Ground")]
        public static Dictionary<string, string> MoriosIslandHighGround = new()
        {
            { "3_01_00004", "Morio's Island - Gear - After First Ramp" },
            { "3_03_00425", "Morio's Island - Coin on First Stone Arch #1" },
            { "3_03_00424", "Morio's Island - Coin Bag on First Stone Arch #1" },
            { "3_03_00423", "Morio's Island - Chest on First Stone Arch" },
            { "3_03_00422", "Morio's Island - Coin Bag on First Stone Arch #2" },
            { "3_03_00421", "Morio's Island - Coin on First Stone Arch #2" },
            { "3_03_00213", "Morio's Island - Coin on First Stone Ramp #1" },
            { "3_03_00212", "Morio's Island - Coin on First Stone Ramp #2" },
            { "3_03_00211", "Morio's Island - Coin on First Stone Ramp #3" },
            { "3_03_00210", "Morio's Island - Coin on First Stone Ramp #4" },
            { "3_03_00221", "Morio's Island - Coin on First Stone Ramp #5" },
            { "3_03_00292", "Morio's Island - Coin on First Stone Ramp #6" },
            { "3_03_00355", "Morio's Island - Coin on First Stone Ramp #7" },
            { "3_03_00387", "Morio's Island - Coin on First Stone Ramp #8" },
            { "3_03_00394", "Morio's Island - Coin on First Stone Ramp #9" },
            { "3_03_00400", "Morio's Island - Coin on First Stone Ramp #10" },
            { "3_03_00426", "Morio's Island - Coin on First Stone Ramp #11" },
            { "3_03_00429", "Morio's Island - Coin on First Stone Ramp #12" },
            { "3_03_00428", "Morio's Island - Coin on First Stone Ramp #13" },
            { "3_03_00427", "Morio's Island - Coin on First Stone Ramp #14" },
            { "3_21_00003", "Morio's Island - Cheese Behind First Stone Ramp" },
            { "3_03_00218", "Morio's Island - Coin Behind First Stone Ramp #1" },
            { "3_03_00216", "Morio's Island - Coin Behind First Stone Ramp #2" },
            { "3_03_00214", "Morio's Island - Coin Behind First Stone Ramp #3" },
            { "3_03_00209", "Morio's Island - Coin Behind First Stone Ramp #4" },
            { "3_03_00208", "Morio's Island - Coin Behind First Stone Ramp #5" },
            { "3_03_00206", "Morio's Island - Coin Behind First Stone Ramp #6" },
            { "3_03_00217", "Morio's Island - Coin Behind First Stone Ramp #7" },
            { "3_03_00215", "Morio's Island - Coin Behind First Stone Ramp #8" },
            { "3_03_00207", "Morio's Island - Coin Behind First Stone Ramp #9" },
            { "3_03_00205", "Morio's Island - Coin Behind First Stone Ramp #10" },
            { "3_03_00350", "Morio's Island - Coin Before Second Checkpoint #1" },
            { "3_03_00349", "Morio's Island - Coin Before Second Checkpoint #2" },
            { "3_03_00348", "Morio's Island - Coin Before Second Checkpoint #3" },
            { "3_03_00347", "Morio's Island - Coin Before Second Checkpoint #4" },
            { "3_03_00346", "Morio's Island - Coin Before Second Checkpoint #5" },
            { "3_09_01125", "Morio's Island - Checkpoint Before Stone Section" },
            { "3_01_00010", "Morio's Island - Gear - On Stone Pedestal" },
            { "3_03_00384", "Morio's Island - Coin on Ramp Island #1" },
            { "3_03_00383", "Morio's Island - Coin on Ramp Island #2" },
            { "3_03_00386", "Morio's Island - Coin on Ramp Island #3" },
            { "3_03_00391", "Morio's Island - Coin on Ramp Island #4" },
            { "3_03_00289", "Morio's Island - Coin in Arrow Towards Home Island #1" },
            { "3_03_00288", "Morio's Island - Coin in Arrow Towards Home Island #2" },
            { "3_03_00287", "Morio's Island - Coin in Arrow Towards Home Island #3" },
            { "3_03_00286", "Morio's Island - Coin in Arrow Towards Home Island #4" },
            { "3_03_00283", "Morio's Island - Coin in Arrow Towards Home Island #5" },
            { "3_03_00285", "Morio's Island - Coin in Arrow Towards Home Island #6" },
            { "3_03_00282", "Morio's Island - Coin in Arrow Towards Home Island #7" },
            { "3_03_00284", "Morio's Island - Coin in Arrow Towards Home Island #8" },
            { "3_03_00281", "Morio's Island - Coin in Arrow Towards Home Island #9" },
            { "3_03_00279", "Morio's Island - Coin in Arrow Towards Home Island #10" },
            { "3_03_00280", "Morio's Island - Coin in Arrow Towards Home Island #11" },
            { "3_03_00278", "Morio's Island - Coin in Arrow Towards Home Island #12" },
            { "3_03_00277", "Morio's Island - Coin in Arrow Towards Home Island #13" },
            { "3_03_00135", "Morio's Island - Coin in Zigzag Leading to Morio's Home #1" },
            { "3_03_00132", "Morio's Island - Coin in Zigzag Leading to Morio's Home #2" },
            { "3_03_00131", "Morio's Island - Coin in Zigzag Leading to Morio's Home #3" },
            { "3_03_00130", "Morio's Island - Coin in Zigzag Leading to Morio's Home #4" },
            { "3_03_00129", "Morio's Island - Coin in Zigzag Leading to Morio's Home #5" },
            { "3_03_00128", "Morio's Island - Coin in Zigzag Leading to Morio's Home #6" },
            { "3_01_00014", "Morio's Island - Gear - Stone Island Above Morio's Home Island" },
            { "3_03_00333", "Morio's Island - Coin Near Fence on Island Leading to Morio's Home #1" },
            { "3_03_00332", "Morio's Island - Coin Near Fence on Island Leading to Morio's Home #2" },
            { "3_03_00331", "Morio's Island - Coin Bag Near Fence on Island Leading to Morio's Home" },
            { "3_03_00198", "Morio's Island - Coin on Gem-Shaped Island #1" },
            { "3_03_00197", "Morio's Island - Coin on Gem-Shaped Island #2" },
            { "3_03_00196", "Morio's Island - Coin on Gem-Shaped Island #3" },
            { "3_03_00195", "Morio's Island - Coin on Gem-Shaped Island #4" },
            { "3_03_00194", "Morio's Island - Coin on Gem-Shaped Island #5" },
            { "3_03_00193", "Morio's Island - Coin on Gem-Shaped Island #6" },
            { "3_03_00192", "Morio's Island - Coin on Gem-Shaped Island #7" },
            { "3_03_00084", "Morio's Island - Coin on Umbrella #1" },
            { "3_03_00085", "Morio's Island - Coin on Umbrella #2" },
            { "3_03_00086", "Morio's Island - Coin on Umbrella #3" },
            { "3_03_00082", "Morio's Island - Coin on Umbrella #4" },
            { "3_03_00083", "Morio's Island - Coin on Umbrella #5" },
            { "3_03_00079", "Morio's Island - Coin on Umbrella #6" },
            { "3_03_00080", "Morio's Island - Coin on Umbrella #7" },
            { "3_03_00081", "Morio's Island - Coin on Umbrella #8" },
            { "3_03_00143", "Morio's Island - Coin Bag on Umbrella" },
            { "3_03_00090", "Morio's Island - Coin on Morio's Garage #1" },
            { "3_03_00091", "Morio's Island - Coin on Morio's Garage #2" },
            { "3_03_00092", "Morio's Island - Coin on Morio's Garage #3" },
            { "3_03_00087", "Morio's Island - Coin on Morio's Garage #4" },
            { "3_03_00088", "Morio's Island - Coin on Morio's Garage #5" },
            { "3_03_00089", "Morio's Island - Coin on Morio's Garage #6" },
            { "3_01_00000", "Morio's Island - Gear - On Morio's Roof" },
            { "3_03_00290", "Morio's Island - Coin Bag on Home Island Stone Pillar #2" },
            { "3_03_00385", "Morio's Island - Chest on Home Island Stone Pillar" },
            { "3_01_00009", "Morio's Island - Gear - On the Rubber Ducks" },
            { "3_03_00014", "Morio's Island - Coin on Low Stone Island After Rubber Ducks #1" },
            { "3_03_00013", "Morio's Island - Coin on Low Stone Island After Rubber Ducks #2" },
            { "3_03_00012", "Morio's Island - Coin on Low Stone Island After Rubber Ducks #3" },
            { "3_03_00011", "Morio's Island - Coin on Low Stone Island After Rubber Ducks #4" },
            { "3_03_00010", "Morio's Island - Coin on Low Stone Island After Rubber Ducks #5" },
            { "3_03_00009", "Morio's Island - Coin on Low Stone Island After Rubber Ducks #6" },
            { "3_03_00008", "Morio's Island - Coin on Low Stone Island After Rubber Ducks #7" },
            { "3_03_00007", "Morio's Island - Coin on Low Stone Island After Rubber Ducks #8" },
            { "3_03_00006", "Morio's Island - Coin on Low Stone Island After Rubber Ducks #9" },
            { "3_03_00005", "Morio's Island - Coin on Low Stone Island After Rubber Ducks #10" },
            { "3_03_00311", "Morio's Island - Coin in Oval on High Stone Island on Rubber Duck Path #1" },
            { "3_03_00308", "Morio's Island - Coin in Oval on High Stone Island on Rubber Duck Path #2" },
            { "3_03_00305", "Morio's Island - Coin in Oval on High Stone Island on Rubber Duck Path #3" },
            { "3_03_00312", "Morio's Island - Coin in Oval on High Stone Island on Rubber Duck Path #4" },
            { "3_03_00310", "Morio's Island - Coin in Oval on High Stone Island on Rubber Duck Path #5" },
            { "3_03_00307", "Morio's Island - Coin in Oval on High Stone Island on Rubber Duck Path #6" },
            { "3_03_00304", "Morio's Island - Coin in Oval on High Stone Island on Rubber Duck Path #7" },
            { "3_03_00302", "Morio's Island - Coin in Oval on High Stone Island on Rubber Duck Path #8" },
            { "3_03_00309", "Morio's Island - Coin in Oval on High Stone Island on Rubber Duck Path #9" },
            { "3_03_00306", "Morio's Island - Coin in Oval on High Stone Island on Rubber Duck Path #10" },
            { "3_03_00303", "Morio's Island - Coin in Oval on High Stone Island on Rubber Duck Path #11" },
            { "3_03_00372", "Morio's Island - Coin in Line on High Stone Island on Rubber Duck Path #1" },
            { "3_03_00371", "Morio's Island - Coin in Line on High Stone Island on Rubber Duck Path #2" },
            { "3_03_00370", "Morio's Island - Coin in Line on High Stone Island on Rubber Duck Path #3" },
            { "3_03_00369", "Morio's Island - Coin in Line on High Stone Island on Rubber Duck Path #4" },
            { "3_03_00368", "Morio's Island - Coin in Line on High Stone Island on Rubber Duck Path #5" },
            { "3_21_00000", "Morio's Island - Cheese on High Stone Island on Rubber Duck Path" },
            { "3_03_00269", "Morio's Island - Coin on High Grass Island on Rubber Duck Path #1" },
            { "3_03_00268", "Morio's Island - Coin on High Grass Island on Rubber Duck Path #2" },
            { "3_03_00267", "Morio's Island - Coin on High Grass Island on Rubber Duck Path #3" },
            { "3_03_00265", "Morio's Island - Coin on High Grass Island on Rubber Duck Path #4" },
            { "3_03_00263", "Morio's Island - Coin on High Grass Island on Rubber Duck Path #5" },
            { "3_03_00170", "Morio's Island - Coin on Low Grass Island on Rubber Duck Path #1" },
            { "3_03_00169", "Morio's Island - Coin on Low Grass Island on Rubber Duck Path #2" },
            { "3_03_00168", "Morio's Island - Coin on Low Grass Island on Rubber Duck Path #3" },
            { "3_03_00167", "Morio's Island - Coin on Low Grass Island on Rubber Duck Path #4" },
            { "3_03_00166", "Morio's Island - Coin on Low Grass Island on Rubber Duck Path #5" },
            { "3_07_00001", "Purchase Propeller Cap" },
        };

        [Description("Morio's Island - Island Near Mori-O-Tron")]
        public static Dictionary<string, string> MoriosIslandIslandNearMoriOTron = new()
        {
            { "3_03_00015", "Morio's Island - Coin Bag on Low Stone Island Near Mori-O-Tron #1" },
            { "3_03_00016", "Morio's Island - Coin on Low Stone Island Near Mori-O-Tron #1" },
            { "3_03_00017", "Morio's Island - Coin on Low Stone Island Near Mori-O-Tron #2" },
            { "3_03_00018", "Morio's Island - Coin on Low Stone Island Near Mori-O-Tron #3" },
            { "3_03_00019", "Morio's Island - Coin on Low Stone Island Near Mori-O-Tron #4" },
            { "3_03_00020", "Morio's Island - Coin on Low Stone Island Near Mori-O-Tron #5" },
            { "3_03_00021", "Morio's Island - Coin Bag on Low Stone Island Near Mori-O-Tron #2" },
        };

        [Description("Morio's Island - Morio's Home Island")]
        public static Dictionary<string, string> MoriosIslandHomeIsland = new()
        {
            { "3_09_00436", "Morio's Island - Checkpoint Near Morio's Home" },
            { "3_03_00043", "Morio's Island - Coin on Home Island Stone Pillar #1" },
            { "3_03_00057", "Morio's Island - Coin on Home Island Stone Pillar #2" },
            { "3_03_00059", "Morio's Island - Coin on Home Island Stone Pillar #3" },
            { "3_03_00058", "Morio's Island - Coin on Home Island Stone Pillar #4" },
            { "3_03_00044", "Morio's Island - Coin on Home Island Stone Pillar #5" },
            { "3_03_00093", "Morio's Island - Coin Bag on Home Island Stone Pillar #1" },
            { "3_03_00003", "Morio's Island - Coin in Ocean #1" },
            { "3_03_00004", "Morio's Island - Coin in Ocean #2" },
            { "3_03_00000", "Morio's Island - Coin in Ocean #3" },
            { "3_03_00001", "Morio's Island - Coin in Ocean #4" },
            { "3_03_00002", "Morio's Island - Coin Bag in Ocean" },
            { "3_21_00002", "Morio's Island - Cheese Near Morio's Home" },
        };

        [Description("Morio's Island - Stone Arch in Ocean Near Morio's Home")]
        public static Dictionary<string, string> MoriosIslandLowStoneArch = new()
        {
            { "3_03_00149", "Morio's Island - Coin on Stone Arch Near Morio's Home #1" },
            { "3_03_00150", "Morio's Island - Coin on Stone Arch Near Morio's Home #2" },
            { "3_03_00153", "Morio's Island - Coin on Stone Arch Near Morio's Home #3" },
            { "3_03_00152", "Morio's Island - Coin on Stone Arch Near Morio's Home #4" },
            { "3_03_00151", "Morio's Island - Coin on Stone Arch Near Morio's Home #5" },
            { "3_03_00156", "Morio's Island - Coin on Stone Arch Near Morio's Home #6" },
            { "3_03_00155", "Morio's Island - Coin Bag on Stone Arch Near Morio's Home" },
            { "3_03_00154", "Morio's Island - Chest Stone Arch Near Morio's Home" },
        };

        [Description("Morio's Island - First Bunny Arch")]
        public static Dictionary<string, string> MoriosIslandFirstBunnyArch = new()
        {
            { "3_03_00431", "Morio's Island - Coin on First Bunny Arch #1" },
            { "3_03_00432", "Morio's Island - Coin on First Bunny Arch #2" },
            { "3_03_00433", "Morio's Island - Coin on First Bunny Arch #3" },
            { "3_03_00434", "Morio's Island - Coin on First Bunny Arch #4" },
            { "3_03_00435", "Morio's Island - Coin on First Bunny Arch #5" },
            { "3_03_00436", "Morio's Island - Coin on First Bunny Arch #6" },
            { "3_02_00000", "Morio's Island - Bunny - On First Optional Path" },
        };

        [Description("Morio's Island - Second Bunny Arch")]
        public static Dictionary<string, string> MoriosIslandSecondBunnyArch = new()
        {
            { "3_03_00417", "Morio's Island - Coin on Second Bunny Arch #1" },
            { "3_03_00420", "Morio's Island - Coin on Second Bunny Arch #2" },
            { "3_03_00419", "Morio's Island - Coin on Second Bunny Arch #3" },
            { "3_03_00418", "Morio's Island - Coin on Second Bunny Arch #4" },
            { "3_03_00412", "Morio's Island - Coin on Second Bunny Arch #5" },
            { "3_03_00411", "Morio's Island - Coin on Second Bunny Arch #6" },
            { "3_03_00410", "Morio's Island - Coin on Second Bunny Arch #7" },
            { "3_03_00413", "Morio's Island - Coin on Second Bunny Arch #8" },
            { "3_03_00416", "Morio's Island - Coin Bag on Second Bunny Arch #1" },
            { "3_03_00414", "Morio's Island - Coin Bag on Second Bunny Arch #2" },
            { "3_02_00001", "Morio's Island - Bunny - On Second Optional Path" },
        };

        [Description("Morio's Island - Center Stone Island")]
        public static Dictionary<string, string> MoriosIslandCenterIsland = new()
        {
            { "3_03_00062", "Morio's Island - Coin on Center Stone Island #1" },
            { "3_03_00061", "Morio's Island - Coin on Center Stone Island #2" },
            { "3_03_00060", "Morio's Island - Coin on Center Stone Island #3" },
            { "3_03_00141", "Morio's Island - Coin on Center Stone Island #4" },
            { "3_03_00140", "Morio's Island - Coin on Center Stone Island #5" },
            { "3_03_00138", "Morio's Island - Coin on Center Stone Island #6" },
            { "3_03_00139", "Morio's Island - Coin on Center Stone Island #7" },
            { "3_03_00137", "Morio's Island - Coin on Center Stone Island #8" },
            { "3_03_00136", "Morio's Island - Coin on Center Stone Island #9" },
            { "3_03_00134", "Morio's Island - Coin on Center Stone Island #10" },
            { "3_03_00133", "Morio's Island - Coin on Center Stone Island #11" },
            { "3_03_00199", "Morio's Island - Coin on Center Stone Island #12" },
            { "3_03_00200", "Morio's Island - Coin on Center Stone Island #13" },
            { "3_03_00202", "Morio's Island - Coin on Center Stone Island #14" },
            { "3_03_00201", "Morio's Island - Coin on Center Stone Island #15" },
            { "3_03_00276", "Morio's Island - Coin on Center Stone Island #16" },
            { "3_03_00275", "Morio's Island - Coin on Center Stone Island #17" },
            { "3_03_00272", "Morio's Island - Coin on Center Stone Island #18" },
            { "3_03_00270", "Morio's Island - Coin on Center Stone Island #19" },
            { "3_03_00271", "Morio's Island - Coin on Center Stone Island #20" },
            { "3_03_00274", "Morio's Island - Coin Bag on Center Stone Island" },
            { "3_03_00273", "Morio's Island - Chest on Center Stone Island" },
        };

        [Description("Morio's Island - Highest Ground")]
        public static Dictionary<string, string> MoriosIslandHighestGround = new()
        {
            { "3_03_00487", "Morio's Island - Coin on Dirt Arch #1" },
            { "3_03_00486", "Morio's Island - Coin on Dirt Arch #2" },
            { "3_03_00482", "Morio's Island - Coin on Dirt Arch #3" },
            { "3_03_00481", "Morio's Island - Coin on Dirt Arch #4" },
            { "3_03_00485", "Morio's Island - Coin Bag on Dirt Arch #1" },
            { "3_03_00483", "Morio's Island - Coin Bag on Dirt Arch #2" },
            { "3_03_00484", "Morio's Island - Chest on Dirt Arch" },
            { "3_03_00462", "Morio's Island - Coin on Highest Center Stone Pillar #1" },
            { "3_03_00461", "Morio's Island - Coin on Highest Center Stone Pillar #2" },
            { "3_03_00460", "Morio's Island - Coin on Highest Center Stone Pillar #3" },
            { "3_03_00459", "Morio's Island - Coin on Highest Center Stone Pillar #4" },
            { "3_03_00458", "Morio's Island - Coin on Highest Center Stone Pillar #5" },
            { "3_03_00457", "Morio's Island - Coin on Highest Center Stone Pillar #6" },
            { "3_03_00456", "Morio's Island - Coin on Highest Center Stone Pillar #7" },
            { "3_03_00409", "Morio's Island - Coin on Center Stone Cliffside #1" },
            { "3_03_00408", "Morio's Island - Coin on Center Stone Cliffside #2" },
            { "3_03_00407", "Morio's Island - Coin Bag on Center Stone Cliffside" },
            { "3_03_00442", "Morio's Island - Coin Bag on Center Stone Clifftop #1" },
            { "3_03_00441", "Morio's Island - Coin Bag on Center Stone Clifftop #2" },
            { "3_03_00440", "Morio's Island - Coin Bag on Center Stone Clifftop #3" },
        };

        [Description("Morio's Home - Starting Area")]
        public static Dictionary<string, string> MoriosHomeStartingArea = new()
        {
            { "3_03_00078", "Morio's Home - Coin on Garage Ramp #1" },
            { "3_03_00144", "Morio's Home - Coin on Garage Ramp #2" },
            { "3_03_00162", "Morio's Home - Coin on Garage Ramp #3" },
            { "3_03_00219", "Morio's Home - Coin on Garage Ramp #4" },
            { "3_03_00252", "Morio's Home - Coin on Garage Ramp #5" },
            { "3_03_00163", "Morio's Home - Coin on Garage Workbench #1" },
            { "3_03_00165", "Morio's Home - Coin on Garage Workbench #2" },
            { "3_03_00171", "Morio's Home - Coin on Garage Workbench #3" },
            { "3_03_00172", "Morio's Home - Coin on Garage Workbench #4" },
            { "3_03_00173", "Morio's Home - Coin on Garage Workbench #5" },
            { "3_03_00183", "Morio's Home - Coin in Living Room #1" },
            { "3_03_00184", "Morio's Home - Coin in Living Room #2" },
            { "3_03_00185", "Morio's Home - Coin in Living Room #3" },
            { "3_03_00186", "Morio's Home - Coin in Living Room #4" },
            { "3_03_00187", "Morio's Home - Coin on Living Room Couch #1" },
            { "3_03_00266", "Morio's Home - Coin on Living Room Couch #2" },
            { "3_03_00301", "Morio's Home - Coin on Living Room Couch #3" },
            { "3_03_00295", "Morio's Home - Coin on Bookshelf #1" },
            { "3_03_00294", "Morio's Home - Coin on Bookshelf #2" },
            { "3_03_00293", "Morio's Home - Coin Bag on Bookshelf" },
            { "3_01_00002", "Morio's Home - Gear - Living Room Nook" },
            { "3_02_00002", "Morio's Home - Bunny - In Hidden Room in Hallway" },
            { "3_03_00107", "Morio's Home - Coin in Hallway #1" },
            { "3_03_00106", "Morio's Home - Coin in Hallway #2" },
            { "3_03_00105", "Morio's Home - Coin in Hallway #3" },
            { "3_03_00104", "Morio's Home - Coin in Hallway #4" },
            { "3_03_00103", "Morio's Home - Coin in Hallway #5" },
            { "3_03_00102", "Morio's Home - Coin in Hallway #6" },
            { "3_03_00101", "Morio's Home - Coin in Hallway #7" },
            { "3_03_00100", "Morio's Home - Coin in Hallway #8" },
            { "3_03_00099", "Morio's Home - Coin in Hallway #9" },
            { "3_03_00096", "Morio's Home - Coin in Hallway #10" },
            { "3_03_00145", "Morio's Home - Coin in Hallway #11" },
            { "3_03_00180", "Morio's Home - Coin in Hallway #12" },
            { "3_03_00220", "Morio's Home - Coin in Hallway #13" },
            { "3_03_00262", "Morio's Home - Coin in Hallway #14" },
            { "3_03_00261", "Morio's Home - Coin in Hallway #15" },
            { "3_03_00259", "Morio's Home - Coin in Hallway #16" },
            { "3_03_00257", "Morio's Home - Coin in Hallway #17" },
            { "3_03_00255", "Morio's Home - Coin in Hallway #18" },
            { "3_03_00254", "Morio's Home - Coin in Hallway #19" },
            { "3_03_00253", "Morio's Home - Coin in Hallway #20" },
            { "3_03_00256", "Morio's Home - Coin in Hallway #21" },
            { "3_03_00258", "Morio's Home - Coin in Hallway #22" },
            { "3_03_00260", "Morio's Home - Coin in Hallway #23" },
            { "3_03_00373", "Morio's Home - Coin in Bedroom Before Checkpoint #1" },
            { "3_03_00374", "Morio's Home - Coin in Bedroom Before Checkpoint #2" },
            { "3_03_00375", "Morio's Home - Coin in Bedroom Before Checkpoint #3" },
            { "3_03_00376", "Morio's Home - Coin in Bedroom Before Checkpoint #4" },
            { "3_03_00377", "Morio's Home - Coin in Bedroom Before Checkpoint #5" },
            { "3_09_00380", "Morio's Home - Checkpoint in Bedroom" },
            { "3_03_00378", "Morio's Home - Coin Leading to Weird Tunnels Door #1" },
            { "3_03_00379", "Morio's Home - Coin Leading to Weird Tunnels Door #2" },
            { "3_03_00380", "Morio's Home - Coin Leading to Weird Tunnels Door #3" },
            { "3_03_00390", "Morio's Home - Coin on Bump in Bedroom #1" },
            { "3_03_00388", "Morio's Home - Coin on Bump in Bedroom #2" },
            { "3_03_00389", "Morio's Home - Coin Bag on Bump in Bedroom" },
            { "3_03_00406", "Morio's Home - Coin on First Bed in Bedroom #1" },
            { "3_03_00430", "Morio's Home - Coin on First Bed in Bedroom #2" },
            { "3_03_00439", "Morio's Home - Coin on Second Bed in Bedroom #1" },
            { "3_03_00447", "Morio's Home - Coin on Second Bed in Bedroom #2" },
            { "3_03_00454", "Morio's Home - Coin on Second Bed in Bedroom #3" },
            { "3_03_00480", "Morio's Home - Coin on Highest Bed in Bedroom #1" },
            { "3_03_00491", "Morio's Home - Coin on Highest Bed in Bedroom #2" },
            { "3_03_00493", "Morio's Home - Coin on Highest Bed in Bedroom #3" },
            { "3_03_00500", "Morio's Home - Coin Bag on Upper Bedroom Platform #1" },
            { "3_03_00498", "Morio's Home - Coin on Upper Bedroom Platform #1" },
            { "3_03_00495", "Morio's Home - Coin on Upper Bedroom Platform #2" },
            { "3_03_00496", "Morio's Home - Coin Bag on Upper Bedroom Platform #2" },
            { "3_03_00497", "Morio's Home - Coin on Upper Bedroom Platform #3" },
            { "3_03_00499", "Morio's Home - Coin on Upper Bedroom Platform #4" },
            { "3_03_00502", "Morio's Home - Coin Bag on Upper Bedroom Platform #3" },
            { "3_03_00504", "Morio's Home - Coin on Upper Bedroom Platform #5" },
            { "3_03_00507", "Morio's Home - Coin on Upper Bedroom Platform #6" },
            { "3_03_00506", "Morio's Home - Coin Bag on Upper Bedroom Platform #4" },
            { "3_03_00505", "Morio's Home - Coin on Upper Bedroom Platform #7" },
            { "3_03_00503", "Morio's Home - Coin on Upper Bedroom Platform #8" },
            { "3_01_00003", "Morio's Home - Gear - Upper Bedroom Platform" },
            { "3_03_00476", "Morio's Home - Coin on Bedroom Path #1" },
            { "3_03_00455", "Morio's Home - Coin on Bedroom Path #2" },
            { "3_03_00448", "Morio's Home - Coin Bag on Bedroom Path" },
            { "3_03_00438", "Morio's Home - Coin on Bedroom Bed Wall #1" },
            { "3_03_00446", "Morio's Home - Coin on Bedroom Bed Wall #2" },
            { "3_03_00453", "Morio's Home - Coin on Bedroom Bed Wall #3" },
            { "3_03_00475", "Morio's Home - Coin on Bedroom Bed Wall #4" },
            { "3_03_00473", "Morio's Home - Coin on Bedroom Bed Wall #5" },
            { "3_03_00451", "Morio's Home - Coin on Bedroom Bed Wall #6" },
            { "3_03_00470", "Morio's Home - Coin on Bedroom Bed Wall #7" },
            { "3_03_00478", "Morio's Home - Coin on Bedroom Bed Wall #8" },
            { "3_03_00490", "Morio's Home - Coin on Bedroom Bed Wall #9" },
            { "3_03_00489", "Morio's Home - Coin on Bedroom Bed Wall #10" },
            { "3_03_00405", "Morio's Home - Coin on Wooden Beam in Bedroom #1" },
            { "3_03_00404", "Morio's Home - Coin on Wooden Beam in Bedroom #2" },
            { "3_03_00402", "Morio's Home - Coin on Wooden Beam in Bedroom #3" },
            { "3_03_00401", "Morio's Home - Coin on Wooden Beam in Bedroom #4" },
            { "3_03_00403", "Morio's Home - Coin Bag on Wooden Beam in Bedroom" },
            { "3_01_00007", "Morio's Home - Gear - In Bedroom Corner" },
            // Special rules
            { "3_03_00395", "Morio's Home - Coin Bag on Garage Wall Shelf" },       // J1
            { "3_01_00015", "Morio's Home - Gear - On Garage Shelf" },
        };

        [Description("Morio's Home - Expert 2 High Ground")]
        public static Dictionary<string, string> MoriosHomeExpert2 = new()
        {
            { "3_03_00356", "Morio's Home - Coin on Garage Shelf Near Gear #1" },
            { "3_03_00357", "Morio's Home - Coin on Garage Shelf Near Gear #2" },
            { "3_03_00358", "Morio's Home - Coin on Garage Shelf Near Gear #3" },
            { "3_03_00366", "Morio's Home - Coin on Garage Shelf Near Gear #4" },
            { "3_03_00297", "Morio's Home - Coin on Garage Shelf Near Tire #1" },
            { "3_03_00298", "Morio's Home - Coin on Garage Shelf Near Tire #2" },
            { "3_03_00299", "Morio's Home - Coin Bag on Garage Shelf Near Tire" },
            { "3_03_00300", "Morio's Home - Chest on Garage Shelf Near Tire" },
            { "3_03_00264", "Morio's Home - Safe in Hidden Room Near Garage" },
            { "3_01_00013", "Morio's Home - Gear - In Hidden Room Near Garage" },
        };

        [Description("Morio's Home - High Ground")]
        public static Dictionary<string, string> MoriosHomeHighGround = new()
        {
            { "3_03_00365", "Morio's Home - Coin Bag on Hallway Ledge #1" },
            { "3_03_00364", "Morio's Home - Coin on Hallway Ledge #1" },
            { "3_03_00363", "Morio's Home - Coin on Hallway Ledge #2" },
            { "3_03_00362", "Morio's Home - Coin on Hallway Ledge #3" },
            { "3_03_00361", "Morio's Home - Coin on Hallway Ledge #4" },
            { "3_03_00360", "Morio's Home - Coin on Hallway Ledge #5" },
            { "3_03_00359", "Morio's Home - Coin Bag on Hallway Ledge #2" },
            { "3_01_00011", "Morio's Home - Gear - Above Hallway" },
        };

        // Only relevant due to Mori-O-Tron
        [Description("Morio's Home - Before Bed Pillars")]
        public static Dictionary<string, string> MoriosHomeBeforeBedPillars = new()
        {
            { "3_09_00425", "Morio's Home - Checkpoint Before Bed Pillars" },
            { "3_03_00443", "Morio's Home - Coin on Bed Pillar #1" },
            { "3_03_00449", "Morio's Home - Coin on Bed Pillar #2" },
            { "3_03_00463", "Morio's Home - Coin on Bed Pillar #3" },
        };

        [Description("Morio's Home - Bed Pillars")]
        public static Dictionary<string, string> MoriosHomeBedPillars = new()
        {
            { "3_03_00469", "Morio's Home - Coin After Bed Pillars #1" },
            { "3_03_00472", "Morio's Home - Coin After Bed Pillars #2" },
            { "3_03_00471", "Morio's Home - Coin After Bed Pillars #3" },
            { "3_03_00467", "Morio's Home - Coin After Bed Pillars #4" },
            { "3_03_00465", "Morio's Home - Coin After Bed Pillars #5" },
            { "3_03_00466", "Morio's Home - Coin After Bed Pillars #6" },
            { "3_01_00012", "Morio's Home - Gear - After Bed Pillars" },
            { "3_03_00494", "Morio's Home - Safe After Bed Pillars" },
        };

        [Description("Morio's Home - Loft")]
        public static Dictionary<string, string> MoriosHomeLoft = new()
        {
            { "3_03_00511", "Morio's Home - Coin in Loft #1" },
            { "3_03_00516", "Morio's Home - Coin in Loft #2" },
            { "3_03_00521", "Morio's Home - Coin in Loft #3" },
            { "3_03_00526", "Morio's Home - Coin in Loft #4" },
            { "3_03_00531", "Morio's Home - Coin in Loft #5" },
            { "3_03_00508", "Morio's Home - Coin in Loft #6" },
            { "3_03_00512", "Morio's Home - Coin in Loft #7" },
            { "3_03_00517", "Morio's Home - Coin in Loft #8" },
            { "3_03_00518", "Morio's Home - Coin in Loft #9" },
            { "3_03_00527", "Morio's Home - Coin in Loft #10" },
            { "3_03_00532", "Morio's Home - Coin in Loft #11" },
            { "3_03_00536", "Morio's Home - Coin in Loft #12" },
            { "3_03_00509", "Morio's Home - Coin in Loft #13" },
            { "3_03_00522", "Morio's Home - Coin in Loft #14" },
            { "3_03_00528", "Morio's Home - Coin in Loft #15" },
            { "3_03_00537", "Morio's Home - Coin in Loft #16" },
            { "3_03_00510", "Morio's Home - Coin in Loft #17" },
            { "3_03_00514", "Morio's Home - Coin in Loft #18" },
            { "3_03_00519", "Morio's Home - Coin in Loft #19" },
            { "3_03_00524", "Morio's Home - Coin in Loft #20" },
            { "3_03_00525", "Morio's Home - Coin in Loft #21" },
            { "3_03_00534", "Morio's Home - Coin in Loft #23" },
            { "3_03_00538", "Morio's Home - Coin in Loft #24" },
            { "3_03_00515", "Morio's Home - Coin in Loft #25" },
            { "3_03_00520", "Morio's Home - Coin in Loft #26" },
            { "3_03_00529", "Morio's Home - Coin in Loft #27" },
            { "3_03_00530", "Morio's Home - Coin in Loft #28" },
            { "3_03_00535", "Morio's Home - Coin in Loft #29" },
            { "3_03_00513", "Morio's Home - Coin Bag in Loft #1" },
            { "3_03_00523", "Morio's Home - Coin Bag in Loft #2" },
            { "3_03_00533", "Morio's Home - Coin Bag in Loft #3" },
        };

        [Description("Morio's Home - Kitchen")]
        public static Dictionary<string, string> MoriosHomeKitchen = new()
        {
            { "3_03_00190", "Morio's Home - Coin on Kitchen Sink" },
            { "3_03_00191", "Morio's Home - Coin on Kitchen Stove" },
            { "3_03_00121", "Morio's Home - Coin in Kitchen Hallway #1" },
            { "3_03_00122", "Morio's Home - Coin in Kitchen Hallway #2" },
            { "3_03_00123", "Morio's Home - Coin in Kitchen Hallway #3" },
            { "3_03_00147", "Morio's Home - Coin on Dining Room Cupboard #1" },
            { "3_03_00148", "Morio's Home - Coin on Dining Room Cupboard #2" },
            { "3_01_00001", "Morio's Home - Gear - In Dining Room Nook" },
            { "3_07_00010", "Purchase Lasagna Hat" },
        };

        [Description("Morio's Home - Kitchen Expert 2")]
        public static Dictionary<string, string> MoriosHomeKitchenExpert2 = new()
        {
            { "3_03_00222", "Morio's Home - Coin on Dining Room Pantry #1" },
            { "3_03_00223", "Morio's Home - Coin on Dining Room Pantry #2" },
            { "3_03_00224", "Morio's Home - Chest on Dining Room Pantry" },
            { "3_03_00354", "Morio's Home - Coin on Kitchen Cabinet #1" },
            { "3_03_00353", "Morio's Home - Coin Bag on Kitchen Cabinet #1" },
            { "3_03_00352", "Morio's Home - Coin Bag on Kitchen Cabinet #2" },
            { "3_03_00351", "Morio's Home - Coin on Kitchen Cabinet #2" },
            { "3_07_00009", "Purchase Pot Hat" },
        };

        [Description("Morio's Home - Kitchen High Ground")]
        public static Dictionary<string, string> MoriosHomeKitchenHighGround = new()
        {
            { "3_03_00396", "Morio's Home - Coin on Path Above Kitchen #1" },
            { "3_03_00397", "Morio's Home - Coin Bag on Path Above Kitchen" },
            { "3_03_00398", "Morio's Home - Coin on Path Above Kitchen #2" },
            { "3_03_00399", "Morio's Home - Coin on Path Above Kitchen #3" },
            { "3_03_00444", "Morio's Home - Coin Bag Above Dining Room" },
            { "3_03_00445", "Morio's Home - Coin on Ramp Above Dining Room #1" },
            { "3_03_00450", "Morio's Home - Coin on Ramp Above Dining Room #2" },
            { "3_03_00452", "Morio's Home - Coin on Ramp Above Dining Room #3" },
            { "3_03_00474", "Morio's Home - Coin on Ramp Above Dining Room #4" },
            { "3_03_00477", "Morio's Home - Coin on Ramp Above Dining Room #5" },
            { "3_03_00479", "Morio's Home - Coin on Ramp Above Dining Room #6" },
            { "3_01_00008", "Morio's Home - Gear - Above Kitchen" },
        };

        [Description("Weird Tunnels - Entrance Area")]
        public static Dictionary<string, string> WeirdTunnelsEntrance = new()
        {
            { "3_03_00068", "Weird Tunnels - Coin on Path Before First Boosts #1" },
            { "3_03_00069", "Weird Tunnels - Coin on Path Before First Boosts #2" },
            { "3_03_00070", "Weird Tunnels - Coin on Path Before First Boosts #3" },
            { "3_03_00071", "Weird Tunnels - Coin on Path Before First Boosts #4" },
            { "3_03_00072", "Weird Tunnels - Coin on Path Before First Boosts #5" },
        };

        [Description("Weird Tunnels - Expert 2")]
        public static Dictionary<string, string> WeirdTunnelsExpert2 = new()
        {
            { "3_03_00073", "Weird Tunnels - Coin on Path Before Second Boosts #1" },
            { "3_03_00074", "Weird Tunnels - Coin on Path Before Second Boosts #2" },
            { "3_03_00075", "Weird Tunnels - Coin on Path Before Second Boosts #3" },
            { "3_03_00076", "Weird Tunnels - Coin on Path Before Second Boosts #4" },
            { "3_03_00077", "Weird Tunnels - Coin on Path Before Second Boosts #5" },
        };

        [Description("Weird Tunnels - Expert 3")]
        public static Dictionary<string, string> WeirdTunnelsExpert3 = new()
        {
            { "3_03_00225", "Weird Tunnels - Coin on Left Upper Path #1" },
            { "3_03_00226", "Weird Tunnels - Coin on Left Upper Path #2" },
            { "3_03_00227", "Weird Tunnels - Coin on Left Upper Path #3" },
            { "3_03_00228", "Weird Tunnels - Coin on Left Upper Path #4" },
            { "3_03_00229", "Weird Tunnels - Coin on Left Upper Path #5" },
            { "3_03_00022", "Weird Tunnels - Coin Surrounding Lower Gear #1" },
            { "3_03_00025", "Weird Tunnels - Coin Surrounding Lower Gear #2" },
            { "3_03_00024", "Weird Tunnels - Coin Bag Near Lower Gear #1" },
            { "3_03_00023", "Weird Tunnels - Coin Surrounding Lower Gear #3" },
            { "3_03_00028", "Weird Tunnels - Coin Surrounding Lower Gear #4" },
            { "3_03_00027", "Weird Tunnels - Coin Surrounding Lower Gear #5" },
            { "3_03_00026", "Weird Tunnels - Coin Surrounding Lower Gear #6" },
            { "3_03_00031", "Weird Tunnels - Coin Surrounding Lower Gear #7" },
            { "3_01_00005", "Weird Tunnels - Gear - On Lower Path" },
            { "3_03_00029", "Weird Tunnels - Coin Surrounding Lower Gear #8" },
            { "3_03_00034", "Weird Tunnels - Coin Surrounding Lower Gear #9" },
            { "3_03_00033", "Weird Tunnels - Coin Surrounding Lower Gear #10" },
            { "3_03_00032", "Weird Tunnels - Coin Surrounding Lower Gear #11" },
            { "3_03_00037", "Weird Tunnels - Coin Surrounding Lower Gear #12" },
            { "3_03_00036", "Weird Tunnels - Coin Bag Near Lower Gear #2" },
            { "3_03_00035", "Weird Tunnels - Coin Surrounding Lower Gear #13" },
            { "3_03_00038", "Weird Tunnels - Coin Surrounding Lower Gear #14" },
            { "3_03_00039", "Weird Tunnels - Coin Leading Towards Exit #1" },
            { "3_03_00040", "Weird Tunnels - Coin Leading Towards Exit #2" },
            { "3_03_00041", "Weird Tunnels - Coin Leading Towards Exit #3" },
            { "3_03_00042", "Weird Tunnels - Coin Leading Towards Exit #4" },
        };

        [Description("Weird Tunnels - High Ground")]
        public static Dictionary<string, string> WeirdTunnelsHighGround = new()
        {
            { "3_03_00234", "Weird Tunnels - Coin on Right Upper Path #1" },
            { "3_03_00233", "Weird Tunnels - Coin on Right Upper Path #2" },
            { "3_03_00232", "Weird Tunnels - Coin on Right Upper Path #3" },
            { "3_03_00231", "Weird Tunnels - Coin on Right Upper Path #4" },
            { "3_03_00230", "Weird Tunnels - Coin on Right Upper Path #5" },
            { "3_03_00235", "Weird Tunnels - Coin Bag on Right Upper Path #1" },
            { "3_03_00238", "Weird Tunnels - Coin on Right Upper Path #6" },
            { "3_03_00237", "Weird Tunnels - Coin on Right Upper Path #7" },
            { "3_03_00236", "Weird Tunnels - Coin on Right Upper Path #8" },
            { "3_03_00241", "Weird Tunnels - Coin on Right Upper Path #9" },
            { "3_03_00240", "Weird Tunnels - Coin on Right Upper Path #10" },
            { "3_03_00239", "Weird Tunnels - Coin on Right Upper Path #11" },
            { "3_03_00244", "Weird Tunnels - Coin on Right Upper Path #12" },
            { "3_01_00006", "Weird Tunnels - Gear - On Upper Path" },
            { "3_03_00242", "Weird Tunnels - Coin on Right Upper Path #13" },
            { "3_03_00247", "Weird Tunnels - Coin on Right Upper Path #14" },
            { "3_03_00246", "Weird Tunnels - Coin on Right Upper Path #15" },
            { "3_03_00245", "Weird Tunnels - Coin on Right Upper Path #16" },
            { "3_03_00250", "Weird Tunnels - Coin on Right Upper Path #17" },
            { "3_03_00249", "Weird Tunnels - Coin on Right Upper Path #18" },
            { "3_03_00248", "Weird Tunnels - Coin on Right Upper Path #19" },
            { "3_03_00251", "Weird Tunnels - Coin Bag on Right Upper Path #2" },
        };


        [Description("Morio's Island - Special Rules")]
        public static Dictionary<string, string> MoriosIslandSpecialRules = new()
        {
            { "Morio's Home - Coin Bag on Garage Wall Shelf", "J1 | X2+B1" },
            { "Morio's Home - Gear - On Garage Shelf", "X3/B1/J1" },
            { "Morio's Home - Gear - Above Hallway", "X1/B1/J2" },
            { "Morio's Home - Gear - Above Kitchen", "X1/B1/J2" },
        };

        #endregion

        #region Bombeach

        [Description("Bombeach - Starting Area")]
        public static Dictionary<string, string> BombeachStartingArea = new()
        {
            { "1_03_00008", "Bombeach - Coin Surrounding Ocean Gear Behind Start #1" },
            { "1_03_00009", "Bombeach - Coin Surrounding Ocean Gear Behind Start #2" },
            { "1_03_00010", "Bombeach - Coin Surrounding Ocean Gear Behind Start #3" },
            { "1_03_00003", "Bombeach - Coin Surrounding Ocean Gear Behind Start #4" },
            { "1_03_00004", "Bombeach - Coin Surrounding Ocean Gear Behind Start #5" },
            { "1_01_00000", "Bombeach - Gear - Ocean Behind Start" },
            { "1_03_00006", "Bombeach - Coin Surrounding Ocean Gear Behind Start #6" },
            { "1_03_00007", "Bombeach - Coin Surrounding Ocean Gear Behind Start #7" },
            { "1_03_00000", "Bombeach - Coin Surrounding Ocean Gear Behind Start #8" },
            { "1_03_00001", "Bombeach - Coin Surrounding Ocean Gear Behind Start #9" },
            { "1_03_00002", "Bombeach - Coin Surrounding Ocean Gear Behind Start #10" },
            { "1_03_00017", "Bombeach - Coin in Ocean Row Left of Start #1" },
            { "1_03_00018", "Bombeach - Coin in Ocean Row Left of Start #2" },
            { "1_03_00019", "Bombeach - Coin in Ocean Row Left of Start #3" },
            { "1_03_00020", "Bombeach - Coin in Ocean Row Left of Start #4" },
            { "1_03_00021", "Bombeach - Coin in Ocean Row Left of Start #5" },
            { "1_03_00025", "Bombeach - Coin in Ocean Ring Left of Start #1" },
            { "1_03_00024", "Bombeach - Coin in Ocean Ring Left of Start #2" },
            { "1_03_00023", "Bombeach - Coin in Ocean Ring Left of Start #3" },
            { "1_03_00028", "Bombeach - Coin in Ocean Ring Left of Start #4" },
            { "1_03_00026", "Bombeach - Coin in Ocean Ring Left of Start #5" },
            { "1_03_00031", "Bombeach - Coin in Ocean Ring Left of Start #6" },
            { "1_03_00030", "Bombeach - Coin in Ocean Ring Left of Start #7" },
            { "1_03_00029", "Bombeach - Coin in Ocean Ring Left of Start #8" },
            { "1_03_00012", "Bombeach - Coin in Ocean Behind Rocks Right of Start #1" },
            { "1_03_00013", "Bombeach - Coin in Ocean Behind Rocks Right of Start #2" },
            { "1_03_00014", "Bombeach - Chest in Ocean Behind Rocks Right of Start" },
            { "1_03_00015", "Bombeach - Coin in Ocean Behind Rocks Right of Start #3" },
            { "1_03_00016", "Bombeach - Coin in Ocean Behind Rocks Right of Start #4" },
            { "1_03_00151", "Bombeach - Coin on Starting Island #1" },
            { "1_03_00152", "Bombeach - Coin on Starting Island #2" },
            { "1_03_00153", "Bombeach - Coin on Starting Island #3" },
            { "1_03_00154", "Bombeach - Coin on Starting Island #4" },
            { "1_03_00155", "Bombeach - Coin on Starting Island #5" },
            { "1_03_00156", "Bombeach - Coin on Starting Island #6" },
            { "1_03_00157", "Bombeach - Coin on Starting Island #7" },
            { "1_03_00158", "Bombeach - Coin on Starting Island #8" },
            { "1_01_00001", "Bombeach - Gear - Fare from Gonono on Starting Beach" },
            { "1_21_00001", "Bombeach - Cheese Behind First Houses Before Beach Hotel" },
            { "1_03_00179", "Bombeach - Coin on Main Road Before Beach Hotel #1" },
            { "1_03_00180", "Bombeach - Coin on Main Road Before Beach Hotel #2" },
            { "1_03_00181", "Bombeach - Coin on Main Road Before Beach Hotel #3" },
            { "1_03_00182", "Bombeach - Coin on Main Road Before Beach Hotel #4" },
            { "1_03_00183", "Bombeach - Coin on Main Road Before Beach Hotel #5" },
            { "1_03_00185", "Bombeach - Coin on Main Road Before Beach Hotel #6" },
            { "1_03_00186", "Bombeach - Coin on Main Road Before Beach Hotel #7" },
            { "1_03_00187", "Bombeach - Coin on Main Road Before Beach Hotel #8" },
            { "1_03_00188", "Bombeach - Coin on Main Road Before Beach Hotel #9" },
            { "1_03_00190", "Bombeach - Coin on Main Road Before Bombable Wall #1" },
            { "1_03_00189", "Bombeach - Coin on Main Road Before Bombable Wall #2" },
            { "1_03_00192", "Bombeach - Coin on Main Road Before Bombable Wall #3" },
            { "1_03_00193", "Bombeach - Coin on Main Road Before Bombable Wall #4" },
            { "1_03_00194", "Bombeach - Coin on Main Road Before Bombable Wall #5" },
            { "1_03_00195", "Bombeach - Coin on Main Road Before Bombable Wall #6" },
            { "1_03_00196", "Bombeach - Coin on Main Road Before Bombable Wall #7" },
            { "1_03_00197", "Bombeach - Coin on Main Road Before Bombable Wall #8" },
            { "1_03_00198", "Bombeach - Coin on Main Road Before Bombable Wall #9" },
            { "1_03_00199", "Bombeach - Coin on Main Road Before Bombable Wall #10" },
            { "1_03_00200", "Bombeach - Coin on Main Road Before Bombable Wall #11" },
            { "1_03_00204", "Bombeach - Coin on Main Road Before Bombable Wall #12" },
            { "1_03_00205", "Bombeach - Coin on Main Road Before Bombable Wall #13" },
            { "1_03_00206", "Bombeach - Coin on Main Road Before Bombable Wall #14" },
            { "1_03_00208", "Bombeach - Coin on Main Road Before Bombable Wall #15" },
            { "1_03_00210", "Bombeach - Coin on Main Road Before Bombable Wall #16" },
            { "1_03_00212", "Bombeach - Coin on Main Road Before Bombable Wall #17" },
            { "1_03_00214", "Bombeach - Coin on Main Road Before Bombable Wall #18" },
            { "1_21_00005", "Bombeach - Cheese by Main Road Bombable Wall" },
            { "1_03_00323", "Bombeach - Coin on Beach Ramp to Bunny Island #1" },
            { "1_03_00315", "Bombeach - Coin on Beach Ramp to Bunny Island #2" },
            { "1_03_00308", "Bombeach - Coin on Beach Ramp to Bunny Island #3" },
            { "1_03_00162", "Bombeach - Coin in Bomb Block Alcove on First Beach #1" },
            { "1_03_00203", "Bombeach - Coin in Bomb Block Alcove on First Beach #2" },
            { "1_03_00160", "Bombeach - Coin in Bomb Block Alcove on First Beach #3" },
            { "1_03_00201", "Bombeach - Coin in Bomb Block Alcove on First Beach #4" },
            { "1_03_00159", "Bombeach - Coin on Spiral Hill Ramp on First Beach #1" },
            { "1_03_00184", "Bombeach - Coin on Spiral Hill Ramp on First Beach #2" },
            { "1_03_00297", "Bombeach - Coin on Spiral Hill Ramp on First Beach #3" },
            { "1_03_00357", "Bombeach - Coin on Spiral Hill Ramp on First Beach #4" },
            { "1_03_00358", "Bombeach - Coin on Spiral Hill Ramp on First Beach #5" },
            { "1_03_00534", "Bombeach - Coin Surrounding Gear on Spiral Hill #1" },
            { "1_03_00537", "Bombeach - Coin Surrounding Gear on Spiral Hill #2" },
            { "1_03_00533", "Bombeach - Coin Surrounding Gear on Spiral Hill #3" },
            { "1_03_00529", "Bombeach - Coin Surrounding Gear on Spiral Hill #4" },
            { "1_03_00538", "Bombeach - Coin Surrounding Gear on Spiral Hill #5" },
            { "1_03_00536", "Bombeach - Coin Surrounding Gear on Spiral Hill #6" },
            { "1_01_00009", "Bombeach - Gear - Top of Spiral Hill on First Beach" },
            { "1_03_00528", "Bombeach - Coin Surrounding Gear on Spiral Hill #7" },
            { "1_03_00526", "Bombeach - Coin Surrounding Gear on Spiral Hill #8" },
            { "1_03_00535", "Bombeach - Coin Surrounding Gear on Spiral Hill #9" },
            { "1_03_00531", "Bombeach - Coin Surrounding Gear on Spiral Hill #10" },
            { "1_03_00527", "Bombeach - Coin Surrounding Gear on Spiral Hill #11" },
            { "1_03_00530", "Bombeach - Coin Surrounding Gear on Spiral Hill #12" },
            { "1_03_00472", "Bombeach - Coin On Plateau Left of Starting Area #1" },
            { "1_03_00473", "Bombeach - Coin On Plateau Left of Starting Area #2" },
            { "1_03_00474", "Bombeach - Coin On Plateau Left of Starting Area #3" },
            { "1_03_00477", "Bombeach - Coin on Plateau Behind Beach Hotel #1" },
            { "1_03_00476", "Bombeach - Coin on Plateau Behind Beach Hotel #2" },
            { "1_03_00478", "Bombeach - Coin on Plateau Behind Beach Hotel #3" },
            { "1_03_00479", "Bombeach - Coin on Plateau Behind Beach Hotel #4" },
            { "1_03_00480", "Bombeach - Coin on Plateau Behind Beach Hotel #5" },
            { "1_03_00483", "Bombeach - Coin on Plateau Behind Beach Hotel #6" },
            { "1_03_00482", "Bombeach - Coin on Plateau Ramp Behind Beach Hotel #1" },
            { "1_03_00521", "Bombeach - Coin on Plateau Ramp Behind Beach Hotel #2" },
            { "1_03_00522", "Bombeach - Coin on Plateau Ramp Behind Beach Hotel #3" },
            { "1_03_00539", "Bombeach - Coin on Plateau Ramp Behind Beach Hotel #4" },
            { "1_03_00546", "Bombeach - Coin on Plateau Ramp Behind Beach Hotel #5" },
            { "1_03_00545", "Bombeach - Coin on Plateau Ramp Behind Beach Hotel #6" },
            { "1_03_00547", "Bombeach - Coin on Plateau Ramp Behind Beach Hotel #7" },
            { "1_09_01200", "Bombeach - Checkpoint After Bombable Wall" },
            { "1_01_00004", "Bombeach - Gear - In Bombable Beach Alcove" },
            { "1_03_00163", "Bombeach - Coin on Pier #1" },
            { "1_03_00164", "Bombeach - Coin on Pier #2" },
            { "1_03_00165", "Bombeach - Coin on Pier #3" },
            { "1_03_00166", "Bombeach - Coin on Pier #4" },
            { "1_03_00167", "Bombeach - Coin on Pier #5" },
            { "1_01_00011", "Bombeach - Gear - On Pier" },
            { "1_03_00316", "Bombeach - Coin on Ocean Ramp Towards Bunny Island #1" },
            { "1_03_00324", "Bombeach - Coin on Ocean Ramp Towards Bunny Island #2" },
            { "1_03_00328", "Bombeach - Coin on Ocean Ramp Towards Bunny Island #3" },
            { "1_03_00067", "Bombeach - Coin in Ocean Under Bridge Road #1" },
            { "1_03_00069", "Bombeach - Coin in Ocean Under Bridge Road #2" },
            { "1_03_00073", "Bombeach - Coin in Ocean Under Bridge Road #3" },
            { "1_03_00072", "Bombeach - Coin in Ocean Under Bridge Road #4" },
            { "1_03_00071", "Bombeach - Coin in Ocean Under Bridge Road #5" },
            { "1_03_00079", "Bombeach - Coin in Ocean Under Bridge Road #6" },
            { "1_03_00078", "Bombeach - Coin in Ocean Under Bridge Road #7" },
            { "1_01_00012", "Bombeach - Gear - In Ocean Under Bridge Road" },
            { "1_03_00076", "Bombeach - Coin in Ocean Under Bridge Road #8" },
            { "1_03_00075", "Bombeach - Coin in Ocean Under Bridge Road #9" },
            { "1_03_00083", "Bombeach - Coin in Ocean Under Bridge Road #10" },
            { "1_03_00082", "Bombeach - Coin in Ocean Under Bridge Road #11" },
            { "1_03_00081", "Bombeach - Coin in Ocean Under Bridge Road #12" },
            { "1_03_00085", "Bombeach - Coin in Ocean Under Bridge Road #13" },
            { "1_03_00087", "Bombeach - Coin in Ocean Under Bridge Road #14" },
            { "1_03_00226", "Bombeach - Coin on Main Road After Bombable Wall #1" },
            { "1_03_00228", "Bombeach - Coin on Main Road After Bombable Wall #2" },
            { "1_03_00230", "Bombeach - Coin on Main Road After Bombable Wall #3" },
            { "1_03_00231", "Bombeach - Coin on Main Road After Bombable Wall #4" },
            { "1_03_00232", "Bombeach - Coin on Main Road After Bombable Wall #5" },
            { "1_03_00367", "Bombeach - Coin on Main Road by Tosla Billboard #1" },
            { "1_03_00371", "Bombeach - Coin on Main Road by Tosla Billboard #2" },
            { "1_03_00374", "Bombeach - Coin on Main Road by Tosla Billboard #3" },
            { "1_03_00375", "Bombeach - Coin on Main Road by Tosla Billboard #4" },
            { "1_03_00376", "Bombeach - Coin on Main Road by Tosla Billboard #5" },
            { "1_03_00380", "Bombeach - Coin on Main Road by Hot Dog Stand #1" },
            { "1_03_00382", "Bombeach - Coin on Main Road by Hot Dog Stand #2" },
            { "1_03_00384", "Bombeach - Coin on Main Road by Hot Dog Stand #3" },
            { "1_03_00387", "Bombeach - Coin on Main Road by Hot Dog Stand #4" },
            { "1_03_00391", "Bombeach - Coin on Main Road by Hot Dog Stand #5" },
            { "1_03_00386", "Bombeach - Coin in Alley by Hot Dog Stand #1" },
            { "1_03_00389", "Bombeach - Coin in Alley by Hot Dog Stand #2" },
            { "1_03_00394", "Bombeach - Coin in Alley by Hot Dog Stand #3" },
            { "1_03_00390", "Bombeach - Coin in Alley by Hot Dog Stand #4" },
            { "1_03_00395", "Bombeach - Coin in Alley by Hot Dog Stand #5" },
            { "1_03_00396", "Bombeach - Coin Bag in Alley by Hot Dog Stand" },
            { "1_03_00422", "Bombeach - Coin on Road to Ocean by Hot Dog Stand #1" },
            { "1_03_00421", "Bombeach - Coin on Road to Ocean by Hot Dog Stand #2" },
            { "1_03_00420", "Bombeach - Coin on Road to Ocean by Hot Dog Stand #3" },
            { "1_03_00419", "Bombeach - Coin on Road to Ocean by Hot Dog Stand #4" },
            { "1_03_00418", "Bombeach - Coin on Road to Ocean by Hot Dog Stand #5" },
            { "1_03_00416", "Bombeach - Coin on Ocean Bridge Road #1" },
            { "1_03_00415", "Bombeach - Coin on Ocean Bridge Road #2" },
            { "1_03_00414", "Bombeach - Coin on Ocean Bridge Road #3" },
            { "1_03_00413", "Bombeach - Coin on Ocean Bridge Road #4" },
            { "1_03_00412", "Bombeach - Coin on Ocean Bridge Road #5" },
            { "1_03_00411", "Bombeach - Coin on Ocean Bridge Road #6" },
            { "1_03_00410", "Bombeach - Coin on Ocean Bridge Road #7" },
            { "1_03_00409", "Bombeach - Coin on Ocean Bridge Road #8" },
            { "1_03_00408", "Bombeach - Coin on Ocean Bridge Road #9" },
            { "1_03_00407", "Bombeach - Coin on Ocean Bridge Road #10" },
            { "1_03_00496", "Bombeach - Coin on Ocean Bridge House Roof #1" },
            { "1_03_00495", "Bombeach - Coin on Ocean Bridge House Roof #2" },
            { "1_03_00525", "Bombeach - Coin on Ocean Bridge House Roof #3" },
            { "1_03_00544", "Bombeach - Coin on Ocean Bridge House Roof #4" },
            { "1_03_00543", "Bombeach - Chest on Ocean Bridge House Roof" },
            { "1_03_00406", "Bombeach - Coin on End of Ocean Bridge #1" },
            { "1_03_00404", "Bombeach - Coin on End of Ocean Bridge #2" },
            { "1_03_00402", "Bombeach - Coin on End of Ocean Bridge #3" },
            { "1_03_00400", "Bombeach - Coin on End of Ocean Bridge #4" },
            { "1_03_00398", "Bombeach - Coin on End of Ocean Bridge #5" },
            { "1_03_00393", "Bombeach - Coin on End of Ocean Bridge #6" },
            { "1_03_00433", "Bombeach - Coin on Main Road After Hat World #1" },
            { "1_03_00434", "Bombeach - Coin on Main Road After Hat World #2" },
            { "1_03_00435", "Bombeach - Coin on Main Road After Hat World #3" },
            { "1_03_00436", "Bombeach - Coin on Main Road After Hat World #4" },
            { "1_03_00437", "Bombeach - Coin on Main Road After Hat World #5" },
            { "1_03_00438", "Bombeach - Coin on Main Road After Hat World #6" },
            { "1_03_00439", "Bombeach - Coin on Main Road After Hat World #7" },
            { "1_03_00510", "Bombeach - Coin on Main Road Before Mario's Pizza #1" },
            { "1_03_00511", "Bombeach - Coin on Main Road Before Mario's Pizza #2" },
            { "1_03_00512", "Bombeach - Coin on Main Road Before Mario's Pizza #3" },
            { "1_03_00513", "Bombeach - Coin on Main Road Before Mario's Pizza #4" },
            { "1_03_00514", "Bombeach - Coin on Main Road Before Mario's Pizza #5" },
            { "1_03_00515", "Bombeach - Coin Behind Mario's Pizza #1" },
            { "1_03_00516", "Bombeach - Coin Behind Mario's Pizza #2" },
            { "1_03_00517", "Bombeach - Coin Behind Mario's Pizza #3" },
            { "1_03_00518", "Bombeach - Coin Behind Mario's Pizza #4" },
            { "1_03_00519", "Bombeach - Coin Behind Mario's Pizza #5" },
            { "1_21_00004", "Bombeach - Cheese Near Mario's Pizza" },
            { "1_01_00010", "Bombeach - Gear - Inside Bomb Block Cage" },
            { "1_03_00505", "Bombeach - Coin on Main Road After Mario's Pizza #1" },
            { "1_03_00506", "Bombeach - Coin on Main Road After Mario's Pizza #2" },
            { "1_03_00507", "Bombeach - Coin on Main Road After Mario's Pizza #3" },
            { "1_03_00508", "Bombeach - Coin on Main Road After Mario's Pizza #4" },
            { "1_03_00509", "Bombeach - Coin on Main Road After Mario's Pizza #5" },
            { "1_03_00562", "Bombeach - Coin on Main Road Before Mountain Tunnel #1" },
            { "1_03_00561", "Bombeach - Coin on Main Road Before Mountain Tunnel #2" },
            { "1_03_00560", "Bombeach - Coin on Main Road Before Mountain Tunnel #3" },
            { "1_03_00559", "Bombeach - Coin on Main Road Before Mountain Tunnel #4" },
            { "1_03_00558", "Bombeach - Coin on Main Road Before Mountain Tunnel #5" },
            { "1_03_00624", "Bombeach - Coin on Main Road in Mountain Tunnel #1" },
            { "1_03_00623", "Bombeach - Coin on Main Road in Mountain Tunnel #2" },
            { "1_03_00622", "Bombeach - Coin on Main Road in Mountain Tunnel #3" },
            { "1_03_00621", "Bombeach - Coin on Main Road in Mountain Tunnel #4" },
            { "1_03_00620", "Bombeach - Coin on Main Road in Mountain Tunnel #5" },
            { "1_03_00627", "Bombeach - Coin Surrounding Timer in Mountain Tunnel Alcove #1" },
            { "1_03_00626", "Bombeach - Coin Surrounding Timer in Mountain Tunnel Alcove #2" },
            { "1_03_00625", "Bombeach - Coin Surrounding Timer in Mountain Tunnel Alcove #3" },
            { "1_03_00630", "Bombeach - Coin Surrounding Timer in Mountain Tunnel Alcove #4" },
            { "1_03_00628", "Bombeach - Coin Surrounding Timer in Mountain Tunnel Alcove #5" },
            { "1_03_00633", "Bombeach - Coin Surrounding Timer in Mountain Tunnel Alcove #6" },
            { "1_03_00632", "Bombeach - Coin Surrounding Timer in Mountain Tunnel Alcove #7" },
            { "1_03_00631", "Bombeach - Coin Surrounding Timer in Mountain Tunnel Alcove #8" },
            { "1_03_00613", "Bombeach - Coin Surrounding Gear in Mountain Tunnel Alcove #1" },
            { "1_03_00614", "Bombeach - Coin Surrounding Gear in Mountain Tunnel Alcove #2" },
            { "1_03_00615", "Bombeach - Coin Surrounding Gear in Mountain Tunnel Alcove #3" },
            { "1_03_00609", "Bombeach - Coin Surrounding Gear in Mountain Tunnel Alcove #4" },
            { "1_01_00006", "Bombeach - Gear - In Mountain Tunnel Alcove" },
            { "1_03_00611", "Bombeach - Coin Surrounding Gear in Mountain Tunnel Alcove #5" },
            { "1_03_00606", "Bombeach - Coin Surrounding Gear in Mountain Tunnel Alcove #6" },
            { "1_03_00607", "Bombeach - Coin Surrounding Gear in Mountain Tunnel Alcove #7" },
            { "1_03_00608", "Bombeach - Coin Surrounding Gear in Mountain Tunnel Alcove #8" },
            { "1_03_00619", "Bombeach - Coin on Main Road After Mountain Tunnel #1" },
            { "1_03_00618", "Bombeach - Coin on Main Road After Mountain Tunnel #2" },
            { "1_03_00617", "Bombeach - Coin on Main Road After Mountain Tunnel #3" },
            { "1_03_00616", "Bombeach - Coin on Main Road After Mountain Tunnel #4" },
            { "1_03_00612", "Bombeach - Coin on Main Road After Mountain Tunnel #5" },
            { "1_03_00637", "Bombeach - Coin on Main Road Before Mountain Hotel #1" },
            { "1_03_00638", "Bombeach - Coin on Main Road Before Mountain Hotel #2" },
            { "1_03_00639", "Bombeach - Coin on Main Road Before Mountain Hotel #3" },
            { "1_03_00640", "Bombeach - Coin on Main Road Before Mountain Hotel #4" },
            { "1_03_00641", "Bombeach - Coin on Main Road Before Mountain Hotel #5" },
            { "1_21_00002", "Bombeach - Cheese Behind Mountain Hotel" },
            { "1_09_01555", "Bombeach - Checkpoint on Top of Mountain" },
            { "1_03_00661", "Bombeach - Coin on Cliff on Mountain Top #1" },
            { "1_03_00662", "Bombeach - Coin on Cliff on Mountain Top #2" },
            { "1_03_00664", "Bombeach - Coin on Cliff on Mountain Top #3" },
            { "1_03_00666", "Bombeach - Coin on Cliff on Mountain Top #4" },
            { "1_03_00668", "Bombeach - Coin on Cliff on Mountain Top #5" },
            { "1_03_00665", "Bombeach - Coin After Checkpoint on Mountain Top #1" },
            { "1_03_00667", "Bombeach - Coin After Checkpoint on Mountain Top #2" },
            { "1_03_00669", "Bombeach - Coin After Checkpoint on Mountain Top #3" },
            { "1_03_00670", "Bombeach - Coin After Checkpoint on Mountain Top #4" },
            { "1_03_00671", "Bombeach - Coin After Checkpoint on Mountain Top #5" },
            { "1_03_00676", "Bombeach - Coin Before Gela-Toni on Mountain Top #1" },
            { "1_03_00675", "Bombeach - Coin Before Gela-Toni on Mountain Top #2" },
            { "1_03_00674", "Bombeach - Coin Before Gela-Toni on Mountain Top #3" },
            { "1_03_00673", "Bombeach - Coin Before Gela-Toni on Mountain Top #4" },
            { "1_03_00672", "Bombeach - Coin Before Gela-Toni on Mountain Top #5" },
            { "1_03_00033", "Bombeach - Coin in Ocean Near Giant Ramp #1" },
            { "1_03_00034", "Bombeach - Coin in Ocean Near Giant Ramp #2" },
            { "1_03_00035", "Bombeach - Coin in Ocean Near Giant Ramp #3" },
            { "1_03_00036", "Bombeach - Coin in Ocean Near Giant Ramp #4" },
            { "1_03_00037", "Bombeach - Coin in Ocean Near Giant Ramp #5" },
            { "1_03_00038", "Bombeach - Coin in Ocean Near Giant Ramp #6" },
            { "1_03_00039", "Bombeach - Coin in Ocean Near Giant Ramp #7" },
            { "1_03_00040", "Bombeach - Coin in Ocean Near Giant Ramp #8" },
            { "1_03_00041", "Bombeach - Coin in Ocean Near Giant Ramp #9" },
            { "1_03_00042", "Bombeach - Coin in Ocean Near Giant Ramp #10" },
            { "1_03_00043", "Bombeach - Coin in Ocean Near Giant Ramp #11" },
            { "1_03_00044", "Bombeach - Coin in Ocean Near Giant Ramp #12" },
            { "1_03_00045", "Bombeach - Coin in Ocean Near Giant Ramp #13" },
            { "1_03_00046", "Bombeach - Coin in Ocean Near Giant Ramp #14" },
            { "1_03_00047", "Bombeach - Coin in Ocean Near Giant Ramp #15" },
            { "1_03_00057", "Bombeach - Coin in Ocean Ring by Pier #1" },
            { "1_03_00056", "Bombeach - Coin in Ocean Ring by Pier #2" },
            { "1_03_00055", "Bombeach - Coin in Ocean Ring by Pier #3" },
            { "1_03_00061", "Bombeach - Coin in Ocean Ring by Pier #4" },
            { "1_03_00059", "Bombeach - Coin in Ocean Ring by Pier #5" },
            { "1_03_00065", "Bombeach - Coin in Ocean Ring by Pier #6" },
            { "1_03_00064", "Bombeach - Coin in Ocean Ring by Pier #7" },
            { "1_03_00063", "Bombeach - Coin in Ocean Ring by Pier #8" },
            { "1_03_00048", "Bombeach - Coin Behind Ocean Rocks Near Pier #1" },
            { "1_03_00049", "Bombeach - Coin Behind Ocean Rocks Near Pier #2" },
            { "1_03_00050", "Bombeach - Coin Behind Ocean Rocks Near Pier #3" },
            { "1_03_00051", "Bombeach - Chest Behind Ocean Rocks Near Pier" },
            { "1_03_00052", "Bombeach - Coin Behind Ocean Rocks Near Pier #4" },
            { "1_03_00053", "Bombeach - Coin Behind Ocean Rocks Near Pier #5" },
            { "1_03_00054", "Bombeach - Coin Behind Ocean Rocks Near Pier #6" },
            { "1_21_00000", "Bombeach - Cheese in Nook Between Beach and Hat World" },
            { "1_03_00377", "Bombeach - Coin on Sidewalk Ledge by Hat World #1" },
            { "1_03_00378", "Bombeach - Coin on Sidewalk Ledge by Hat World #2" },
            { "1_03_00379", "Bombeach - Coin on Sidewalk Ledge by Hat World #3" },
            { "1_03_00383", "Bombeach - Coin on Sidewalk Ledge by Hat World #4" },
            { "1_03_00385", "Bombeach - Coin on Sidewalk Ledge by Hat World #5" },
            { "1_03_00388", "Bombeach - Coin on Sidewalk Ledge by Hat World #6" },
            { "1_03_00392", "Bombeach - Coin on Sidewalk Ledge by Hat World #7" },
            { "1_03_00397", "Bombeach - Coin on Sidewalk Ledge by Hat World #8" },
            { "1_03_00399", "Bombeach - Coin on Sidewalk Ledge by Hat World #9" },
            { "1_03_00401", "Bombeach - Coin on Sidewalk Ledge by Hat World #10" },
            { "1_03_00403", "Bombeach - Coin on Sidewalk Ledge by Hat World #11" },
            { "1_03_00405", "Bombeach - Coin on Sidewalk Ledge by Hat World #12" },
            { "1_03_00423", "Bombeach - Coin on Sidewalk Ledge by Hat World #13" },
            { "1_03_00424", "Bombeach - Coin on Sidewalk Ledge by Hat World #14" },
            { "1_03_00425", "Bombeach - Coin on Sidewalk Ledge by Hat World #15" },
            { "1_03_00426", "Bombeach - Chest on Sidewalk Ledge by Hat World" },
            { "1_03_00171", "Bombeach - Coin on Gonono's Desert Island #1" },
            { "1_03_00170", "Bombeach - Coin on Gonono's Desert Island #2" },
            { "1_03_00169", "Bombeach - Coin on Gonono's Desert Island #3" },
            { "1_03_00172", "Bombeach - Coin on Gonono's Desert Island #4" },
            { "1_03_00173", "Bombeach - Coin on Gonono's Desert Island #5" },
            { "1_03_00174", "Bombeach - Coin on Gonono's Desert Island #6" },
            { "1_03_00175", "Bombeach - Coin on Gonono's Desert Island #7" },
            { "1_03_00178", "Bombeach - Coin on Gonono's Desert Island #8" },
            { "1_03_00177", "Bombeach - Coin on Gonono's Desert Island #9" },
            { "1_03_00176", "Bombeach - Coin on Gonono's Desert Island #10" },
            { "1_03_00229", "Bombeach - Coin on Grass Next to Fence by Beach #1" },
            { "1_03_00227", "Bombeach - Coin on Grass Next to Fence by Beach #2" },
            { "1_03_00225", "Bombeach - Coin on Grass Next to Fence by Beach #3" },
            { "1_03_00224", "Bombeach - Coin on Grass Next to Fence by Beach #4" },
            { "1_03_00223", "Bombeach - Coin on Grass Next to Fence by Beach #5" },
            { "1_03_00222", "Bombeach - Coin on Grass Next to Fence by Beach #6" },
            { "1_03_00221", "Bombeach - Coin Bag on Grass Next to Fence by Beach" },
            { "1_03_00220", "Bombeach - Coin on Grass Next to Fence by Beach #7" },
            { "1_03_00219", "Bombeach - Coin on Grass Next to Fence by Beach #8" },
            { "1_03_00218", "Bombeach - Coin on Grass Next to Fence by Beach #9" },
            { "1_03_00217", "Bombeach - Coin on Grass Next to Fence by Beach #10" },
            { "1_03_00216", "Bombeach - Coin on Grass Next to Fence by Beach #11" },
            { "1_03_00215", "Bombeach - Coin on Grass Next to Fence by Beach #12" },
            { "1_03_00213", "Bombeach - Coin on Grass Next to Fence by Beach #13" },
            { "1_03_00211", "Bombeach - Coin on Grass Next to Fence by Beach #14" },
            { "1_03_00209", "Bombeach - Coin on Grass Next to Fence by Beach #15" },
            { "1_03_00207", "Bombeach - Coin on Grass Next to Fence by Beach #16" },
            { "1_03_00062", "Bombeach - Coin in Ocean Near Gonono's Desert Island #1" },
            { "1_03_00066", "Bombeach - Coin in Ocean Near Gonono's Desert Island #2" },
            { "1_03_00068", "Bombeach - Coin in Ocean Near Gonono's Desert Island #3" },
            { "1_03_00070", "Bombeach - Coin in Ocean Near Gonono's Desert Island #4" },
            { "1_03_00074", "Bombeach - Coin in Ocean Near Gonono's Desert Island #5" },
            { "1_03_00080", "Bombeach - Coin in Ocean Near Gonono's Desert Island #6" },
            { "1_03_00084", "Bombeach - Coin in Ocean Near Gonono's Desert Island #7" },
            { "1_03_00086", "Bombeach - Coin in Ocean Near Gonono's Desert Island #8" },
            { "1_03_00088", "Bombeach - Coin in Ocean Near Gonono's Desert Island #9" },
            { "1_03_00089", "Bombeach - Coin in Ocean Near Gonono's Desert Island #10" },
            { "1_03_00494", "Bombeach - Coin on Roof Near Hat World #1" },
            { "1_03_00493", "Bombeach - Coin on Roof Near Hat World #2" },
            { "1_03_00524", "Bombeach - Coin on Roof Near Hat World #3" },
            { "1_03_00542", "Bombeach - Coin on Roof Near Hat World #4" },
            { "1_03_00541", "Bombeach - Coin Bag on Roof Near Hat World" },
            { "1_03_00540", "Bombeach - Coin on Roof Near Hat World #5" },
            { "1_03_00523", "Bombeach - Coin on Roof Near Hat World #6" },
            { "1_03_00432", "Bombeach - Coin Behind Houses Across from Hat World #1" },
            { "1_03_00431", "Bombeach - Coin Behind Houses Across from Hat World #2" },
            { "1_03_00430", "Bombeach - Coin Behind Houses Across from Hat World #3" },
            { "1_03_00429", "Bombeach - Coin Behind Houses Across from Hat World #4" },
            { "1_03_00428", "Bombeach - Coin Behind Houses Across from Hat World #5" },
            { "1_03_00427", "Bombeach - Coin Bag Behind Houses Across from Hat World" },
            { "1_21_00006", "Bombeach - Cheese Behind Houses Across from Hat World" },
            { "1_03_00502", "Bombeach - Coin Behind Bomb Block Cage #1" },
            { "1_03_00499", "Bombeach - Coin Behind Bomb Block Cage #2" },
            { "1_03_00503", "Bombeach - Coin Behind Bomb Block Cage #3" },
            { "1_03_00500", "Bombeach - Coin Bag Behind Bomb Block Cage" },
            { "1_03_00497", "Bombeach - Coin Behind Bomb Block Cage #4" },
            { "1_03_00501", "Bombeach - Coin Behind Bomb Block Cage #5" },
            { "1_03_00498", "Bombeach - Coin Behind Bomb Block Cage #6" },
            { "1_21_00003", "Bombeach - Cheese Behind Bomb Block Cage" },
            { "1_03_00107", "Bombeach - Coin in Ocean Ring Near Cave Entrance #1" },
            { "1_03_00110", "Bombeach - Coin in Ocean Ring Near Cave Entrance #2" },
            { "1_03_00113", "Bombeach - Coin in Ocean Ring Near Cave Entrance #3" },
            { "1_03_00108", "Bombeach - Coin in Ocean Ring Near Cave Entrance #4" },
            { "1_03_00114", "Bombeach - Coin in Ocean Ring Near Cave Entrance #5" },
            { "1_03_00109", "Bombeach - Coin in Ocean Ring Near Cave Entrance #6" },
            { "1_03_00112", "Bombeach - Coin in Ocean Ring Near Cave Entrance #7" },
            { "1_03_00115", "Bombeach - Coin in Ocean Ring Near Cave Entrance #8" },
            { "1_03_00090", "Bombeach - Coin in Ocean Path Between Rocks #1" },
            { "1_03_00091", "Bombeach - Coin in Ocean Path Between Rocks #2" },
            { "1_03_00092", "Bombeach - Coin in Ocean Path Between Rocks #3" },
            { "1_03_00094", "Bombeach - Coin in Ocean Path Between Rocks #4" },
            { "1_03_00096", "Bombeach - Coin in Ocean Path Between Rocks #5" },
            { "1_03_00098", "Bombeach - Chest in Ocean Path Between Rocks" },
            { "1_03_00100", "Bombeach - Coin in Ocean Path Between Rocks #6" },
            { "1_03_00102", "Bombeach - Coin in Ocean Path Between Rocks #7" },
            { "1_03_00104", "Bombeach - Coin in Ocean Path Between Rocks #8" },
            { "1_03_00105", "Bombeach - Coin in Ocean Path Between Rocks #9" },
            { "1_03_00106", "Bombeach - Coin in Ocean Path Between Rocks #10" },
            { "1_03_00242", "Bombeach - Coin on Island Near Cave Entrance #1" },
            { "1_03_00243", "Bombeach - Coin on Island Near Cave Entrance #2" },
            { "1_03_00248", "Bombeach - Coin on Island Near Cave Entrance #3" },
            { "1_03_00247", "Bombeach - Coin on Island Near Cave Entrance #4" },
            { "1_03_00245", "Bombeach - Coin on Island Near Cave Entrance #5" },
            { "1_03_00244", "Bombeach - Coin on Island Near Cave Entrance #6" },
            { "1_03_00249", "Bombeach - Coin on Island Near Cave Entrance #7" },
            { "1_03_00250", "Bombeach - Coin on Island Near Cave Entrance #8" },
            { "1_03_00095", "Bombeach - Coin in Ocean Near 3 Times MMA World Champion! #1" },
            { "1_03_00097", "Bombeach - Coin in Ocean Near 3 Times MMA World Champion! #2" },
            { "1_03_00099", "Bombeach - Coin in Ocean Near 3 Times MMA World Champion! #3" },
            { "1_03_00101", "Bombeach - Coin in Ocean Near 3 Times MMA World Champion! #4" },
            { "1_03_00103", "Bombeach - Coin in Ocean Near 3 Times MMA World Champion! #5" },
            { "1_03_00116", "Bombeach - Coin in Ocean Near Dave Diver #1" },
            { "1_03_00117", "Bombeach - Coin in Ocean Near Dave Diver #2" },
            { "1_03_00118", "Bombeach - Coin in Ocean Near Dave Diver #3" },
            { "1_03_00119", "Bombeach - Coin in Ocean Near Dave Diver #4" },
            { "1_03_00120", "Bombeach - Coin in Ocean Near Dave Diver #5" },
            { "1_03_00126", "Bombeach - Coin in Ocean Near Gem-Shaped Islands #1" },
            { "1_03_00127", "Bombeach - Coin in Ocean Near Gem-Shaped Islands #2" },
            { "1_03_00128", "Bombeach - Coin in Ocean Near Gem-Shaped Islands #3" },
            { "1_03_00129", "Bombeach - Coin in Ocean Near Gem-Shaped Islands #4" },
            { "1_03_00130", "Bombeach - Coin in Ocean Near Gem-Shaped Islands #5" },
            { "1_03_00131", "Bombeach - Coin in Ocean Behind Island Near Cave Entrance #1" },
            { "1_03_00132", "Bombeach - Coin in Ocean Behind Island Near Cave Entrance #2" },
            { "1_03_00133", "Bombeach - Coin in Ocean Behind Island Near Cave Entrance #3" },
            { "1_03_00134", "Bombeach - Coin in Ocean Behind Island Near Cave Entrance #4" },
            { "1_03_00135", "Bombeach - Coin in Ocean Behind Island Near Cave Entrance #5" },
            { "1_03_00136", "Bombeach - Coin in Ocean Behind Island Near Cave Entrance #6" },
            { "1_03_00121", "Bombeach - Coin in Ocean Behind Island Near Cave Entrance #7" },
            { "1_03_00122", "Bombeach - Coin in Ocean Behind Island Near Cave Entrance #8" },
            { "1_03_00123", "Bombeach - Coin in Ocean Behind Island Near Cave Entrance #9" },
            { "1_03_00124", "Bombeach - Coin in Ocean Behind Island Near Cave Entrance #10" },
            { "1_03_00125", "Bombeach - Coin in Ocean Behind Island Near Cave Entrance #11" },
            { "1_01_00015", "Bombeach - Gear - Defeat Bomboss" },
            // Special rules
            { "1_02_00001", "Bombeach - Bunny - Under Mountain Hotel" },
        };

        [Description("Bombeach - Easy Bomb Jumps")]
        public static Dictionary<string, string> BombeachEasyBombJumps = new()
        {
            // All near cannons, repeatable bomb sources
            { "1_01_00013", "Bombeach - Gear - Desert Island Pedestal" },
            { "1_03_00322", "Bombeach - Coin on Bunny Island #1" },
            { "1_03_00314", "Bombeach - Coin on Bunny Island #2" },
            { "1_03_00307", "Bombeach - Coin on Bunny Island #3" },
            { "1_03_00301", "Bombeach - Coin on Bunny Island #4" },
            { "1_03_00321", "Bombeach - Coin on Bunny Island #5" },
            { "1_03_00313", "Bombeach - Coin on Bunny Island #6" },
            { "1_03_00306", "Bombeach - Coin on Bunny Island #7" },
            { "1_03_00300", "Bombeach - Coin on Bunny Island #8" },
            { "1_03_00320", "Bombeach - Coin on Bunny Island #9" },
            { "1_03_00312", "Bombeach - Coin on Bunny Island #10" },
            { "1_03_00305", "Bombeach - Coin on Bunny Island #11" },
            { "1_03_00299", "Bombeach - Coin on Bunny Island #12" },
            { "1_03_00327", "Bombeach - Coin on Bunny Island #13" },
            { "1_03_00319", "Bombeach - Coin on Bunny Island #14" },
            { "1_02_00002", "Bombeach - Bunny - On Island" },
            { "1_03_00304", "Bombeach - Coin on Bunny Island #15" },
            { "1_03_00326", "Bombeach - Coin on Bunny Island #16" },
            { "1_03_00318", "Bombeach - Coin on Bunny Island #17" },
            { "1_03_00310", "Bombeach - Coin on Bunny Island #18" },
            { "1_03_00303", "Bombeach - Coin on Bunny Island #19" },
            { "1_03_00325", "Bombeach - Coin on Bunny Island #20" },
            { "1_03_00317", "Bombeach - Coin on Bunny Island #21" },
            { "1_03_00309", "Bombeach - Coin on Bunny Island #22" },
            { "1_03_00302", "Bombeach - Coin on Bunny Island #23" },
            { "1_03_00590", "Bombeach - Chest on Top of Hat World" },
            { "1_03_00490", "Bombeach - Coin on Gem-Shaped Platform Near Bombable Wall #1" },
            { "1_03_00487", "Bombeach - Coin on Gem-Shaped Platform Near Bombable Wall #2" },
            { "1_03_00491", "Bombeach - Coin on Gem-Shaped Platform Near Bombable Wall #3" },
            { "1_01_00005", "Bombeach - Gear - On Gem-Shaped Platform Near Bombable Wall" },
            { "1_03_00485", "Bombeach - Coin on Gem-Shaped Platform Near Bombable Wall #4" },
            { "1_03_00489", "Bombeach - Coin on Gem-Shaped Platform Near Bombable Wall #5" },
            { "1_03_00486", "Bombeach - Coin on Gem-Shaped Platform Near Bombable Wall #6" },
            { "1_01_00002", "Bombeach - Gear - Top of Hill to Right of Bombable Wall" },
            { "1_03_00556", "Bombeach - Coin on Hill to Right of Bombable Wall #1" },
            { "1_03_00555", "Bombeach - Coin on Hill to Right of Bombable Wall #2" },
            { "1_03_00554", "Bombeach - Coin on Hill to Right of Bombable Wall #3" },
            { "1_03_00553", "Bombeach - Coin on Hill to Right of Bombable Wall #4" },
            { "1_03_00552", "Bombeach - Coin on Hill to Right of Bombable Wall #5" },
            { "1_03_00551", "Bombeach - Coin on Hill to Right of Bombable Wall #6" },
            { "1_03_00550", "Bombeach - Coin on Hill to Right of Bombable Wall #7" },
            { "1_03_00549", "Bombeach - Coin on Hill to Right of Bombable Wall #8" },
            { "1_03_00603", "Bombeach - Coin on Ramp on Hill to Right of Bombable Wall #1" },
            { "1_03_00604", "Bombeach - Coin on Ramp on Hill to Right of Bombable Wall #2" },
            { "1_03_00605", "Bombeach - Coin on Ramp on Hill to Right of Bombable Wall #3" },
            { "1_03_00356", "Bombeach - Coin on Slanted Cliff Off Hill to Right of Bombable Wall #1" },
            { "1_03_00355", "Bombeach - Coin on Slanted Cliff Off Hill to Right of Bombable Wall #2" },
            { "1_03_00354", "Bombeach - Coin on Slanted Cliff Off Hill to Right of Bombable Wall #3" },
            { "1_03_00364", "Bombeach - Coin on Slanted Cliff Off Hill to Right of Bombable Wall #4" },
            { "1_03_00362", "Bombeach - Coin on Slanted Cliff Off Hill to Right of Bombable Wall #5" },
            { "1_03_00450", "Bombeach - Coin on Slanted Cliff Off Hill to Right of Bombable Wall #6" },
            { "1_03_00449", "Bombeach - Coin on Slanted Cliff Off Hill to Right of Bombable Wall #7" },
            { "1_03_00448", "Bombeach - Coin on Slanted Cliff Off Hill to Right of Bombable Wall #8" },

            // Not near repeatable bomb sources, but basically right next to bombs
            { "1_03_00295", "Bombeach - Coin on Platform on Right Side of First Beach #1" },
            { "1_03_00296", "Bombeach - Coin on Platform on Right Side of First Beach #2" },
            { "1_03_00353", "Bombeach - Coin on Platform on Right Side of First Beach #3" },
            { "1_03_00359", "Bombeach - Coin on Platform on Right Side of First Beach #4" },
            { "1_03_00360", "Bombeach - Coin on Platform on Right Side of First Beach #5" },
        };

        // These require bomb luring, one-offs, or other outside-the-box thinking
        // Otherwise these *must be* obtainable with either boost or jump
        [Description("Bombeach - Expert 1 Bomb Jumps")]
        public static Dictionary<string, string> BombeachExpert1BombJumps = new()
        {
            { "1_03_00703", "Bombeach - Coin on Pedestal in Bomboss Arena #1" },
            { "1_03_00700", "Bombeach - Coin on Pedestal in Bomboss Arena #2" },
            { "1_03_00702", "Bombeach - Coin on Pedestal in Bomboss Arena #3" },
            { "1_03_00699", "Bombeach - Coin on Pedestal in Bomboss Arena #4" },
            { "1_03_00492", "Bombeach - Coin Bag Above Hot Dog Stand" },
            { "1_03_00601", "Bombeach - Chest by Orange Block Bridge" },
            { "1_03_00594", "Bombeach - Coin on Orange Block Bridge #7" },
            { "1_03_00593", "Bombeach - Coin on Orange Block Bridge #8" },
            { "1_03_00592", "Bombeach - Coin on Orange Block Bridge #9" },
            { "1_03_00365", "Bombeach - Coin on Gem-Shaped Platform Near Tosla Billboard #1" },
            { "1_03_00366", "Bombeach - Coin on Gem-Shaped Platform Near Tosla Billboard #2" },
            { "1_03_00368", "Bombeach - Coin on Gem-Shaped Platform Near Tosla Billboard #3" },
            { "1_03_00370", "Bombeach - Coin on Gem-Shaped Platform Near Tosla Billboard #4" },
            { "1_03_00372", "Bombeach - Coin on Gem-Shaped Platform Near Tosla Billboard #5" },
            { "1_03_00373", "Bombeach - Coin on Gem-Shaped Platform Near Tosla Billboard #6" },
            { "1_03_00330", "Bombeach - Coin on Gem-Shaped Platform Near Morco #1" },
            { "1_03_00331", "Bombeach - Coin on Gem-Shaped Platform Near Morco #2" },
            { "1_03_00335", "Bombeach - Coin on Gem-Shaped Platform Near Morco #3" },
            { "1_03_00337", "Bombeach - Coin on Gem-Shaped Platform Near Morco #4" },
            { "1_03_00341", "Bombeach - Coin on Gem-Shaped Platform Near Morco #5" },
            { "1_03_00342", "Bombeach - Coin on Gem-Shaped Platform Near Morco #6" },
            { "1_03_00647", "Bombeach - Coin in Ring on First High Ocean Pillar #1" },
            { "1_03_00650", "Bombeach - Coin in Ring on First High Ocean Pillar #2" },
            { "1_03_00648", "Bombeach - Coin in Ring on First High Ocean Pillar #3" },
            { "1_03_00652", "Bombeach - Coin in Ring on First High Ocean Pillar #4" },
            { "1_03_00649", "Bombeach - Coin in Ring on First High Ocean Pillar #5" },
            { "1_03_00655", "Bombeach - Coin in Ring on First High Ocean Pillar #6" },
            { "1_03_00651", "Bombeach - Coin in Ring on First High Ocean Pillar #7" },
            { "1_03_00657", "Bombeach - Coin in Ring on First High Ocean Pillar #8" },
            { "1_03_00654", "Bombeach - Coin in Ring on First High Ocean Pillar #9" },
            { "1_03_00658", "Bombeach - Coin in Ring on First High Ocean Pillar #10" },
            { "1_03_00656", "Bombeach - Coin in Ring on First High Ocean Pillar #11" },
            { "1_03_00659", "Bombeach - Coin in Ring on First High Ocean Pillar #12" },
            { "1_03_00466", "Bombeach - Coin on Gem-Shaped Island With Timer #1" },
            { "1_03_00469", "Bombeach - Coin on Gem-Shaped Island With Timer #2" },
            { "1_03_00465", "Bombeach - Coin on Gem-Shaped Island With Timer #3" },
            { "1_03_00471", "Bombeach - Coin on Gem-Shaped Island With Timer #4" },
            { "1_03_00467", "Bombeach - Coin on Gem-Shaped Island With Timer #5" },
            { "1_03_00470", "Bombeach - Coin on Gem-Shaped Island With Timer #6" },
            { "1_03_00447", "Bombeach - Coin on Gem-Shaped Island With Gear #1" },
            { "1_03_00446", "Bombeach - Coin on Gem-Shaped Island With Gear #2" },
            { "1_03_00445", "Bombeach - Coin on Gem-Shaped Island With Gear #3" },
            { "1_01_00007", "Bombeach - Gear - On Gem-Shaped Island" },
            { "1_03_00443", "Bombeach - Coin on Gem-Shaped Island With Gear #4" },
            { "1_03_00442", "Bombeach - Coin on Gem-Shaped Island With Gear #5" },
            { "1_03_00441", "Bombeach - Coin on Gem-Shaped Island With Gear #6" },
            { "1_03_00352", "Bombeach - Coin Bag on Gem-Shaped Island With Chest #1" },
            { "1_03_00351", "Bombeach - Coin on Gem-Shaped Island With Chest #1" },
            { "1_03_00350", "Bombeach - Coin on Gem-Shaped Island With Chest #2" },
            { "1_03_00349", "Bombeach - Chest on Gem-Shaped Island" },
            { "1_03_00348", "Bombeach - Coin on Gem-Shaped Island With Chest #3" },
            { "1_03_00347", "Bombeach - Coin on Gem-Shaped Island With Chest #4" },
            { "1_03_00346", "Bombeach - Coin Bag on Gem-Shaped Island With Chest #2" },
            { "1_03_00345", "Bombeach - Coin in Ring on First Island Near Ocean Bridge #1" },
            { "1_03_00340", "Bombeach - Coin in Ring on First Island Near Ocean Bridge #2" },
            { "1_03_00334", "Bombeach - Coin in Ring on First Island Near Ocean Bridge #3" },
            { "1_03_00344", "Bombeach - Coin in Ring on First Island Near Ocean Bridge #4" },
            { "1_03_00333", "Bombeach - Coin in Ring on First Island Near Ocean Bridge #5" },
            { "1_03_00343", "Bombeach - Coin in Ring on First Island Near Ocean Bridge #6" },
            { "1_03_00338", "Bombeach - Coin in Ring on First Island Near Ocean Bridge #7" },
            { "1_03_00332", "Bombeach - Coin in Ring on First Island Near Ocean Bridge #8" },
            { "1_03_00239", "Bombeach - Coin Near Gear on Island Near Ocean Bridge #1" },
            { "1_03_00241", "Bombeach - Coin Near Gear on Island Near Ocean Bridge #2" },
            { "1_03_00238", "Bombeach - Coin Near Gear on Island Near Ocean Bridge #3" },
            { "1_03_00234", "Bombeach - Coin Near Gear on Island Near Ocean Bridge #4" },
            { "1_03_00240", "Bombeach - Coin Near Gear on Island Near Ocean Bridge #5" },
            { "1_03_00237", "Bombeach - Coin Near Gear on Island Near Ocean Bridge #6" },
            { "1_03_00233", "Bombeach - Coin Near Gear on Island Near Ocean Bridge #7" },
            { "1_03_00236", "Bombeach - Coin Near Gear on Island Near Ocean Bridge #8" },
            { "1_01_00003", "Bombeach - Gear - Island Near Ocean Bridge" },
        };

        // These require long-distance bomb luring
        [Description("Bombeach - Expert 2 Bomb Jumps")]
        public static Dictionary<string, string> BombeachExpert2BombJumps = new()
        {
            { "1_03_00141", "Bombeach - Coin in Secret Ocean Area Past Gem-Shaped Islands #1" },
            { "1_03_00146", "Bombeach - Coin in Secret Ocean Area Past Gem-Shaped Islands #2" },
            { "1_03_00149", "Bombeach - Coin in Secret Ocean Area Past Gem-Shaped Islands #3" },
            { "1_03_00142", "Bombeach - Coin in Secret Ocean Area Past Gem-Shaped Islands #4" },
            { "1_03_00147", "Bombeach - Coin in Secret Ocean Area Past Gem-Shaped Islands #5" },
            { "1_03_00138", "Bombeach - Coin in Secret Ocean Area Past Gem-Shaped Islands #6" },
            { "1_03_00143", "Bombeach - Coin Bag in Secret Ocean Area Past Gem-Shaped Islands #1" },
            { "1_03_00148", "Bombeach - Coin in Secret Ocean Area Past Gem-Shaped Islands #7" },
            { "1_03_00139", "Bombeach - Coin Bag in Secret Ocean Area Past Gem-Shaped Islands #2" },
            { "1_03_00144", "Bombeach - Coin Bag in Secret Ocean Area Past Gem-Shaped Islands #3" },
        };

        [Description("Bombeach - Jump or Boost")]
        public static Dictionary<string, string> BombeachJumpOrBoost = new()
        {
            { "1_03_00642", "Bombeach - Coin in Row on Second High Ocean Pillar #1" },
            { "1_03_00643", "Bombeach - Coin in Row on Second High Ocean Pillar #2" },
            { "1_03_00644", "Bombeach - Coin in Row on Second High Ocean Pillar #3" },
            { "1_03_00645", "Bombeach - Coin in Row on Second High Ocean Pillar #4" },
            { "1_03_00646", "Bombeach - Coin in Row on Second High Ocean Pillar #5" },
            { "1_03_00660", "Bombeach - Coin in Row on Second High Ocean Pillar #6" },
            { "1_03_00677", "Bombeach - Coin in Row on Second High Ocean Pillar #7" },
        };

        [Description("Bombeach - Distant High Islands")]
        public static Dictionary<string, string> BombeachDistantHighIslands = new()
        {
            { "1_03_00681", "Bombeach - Coin in Ring Around High Ocean Pillar Gear #1" },
            { "1_03_00680", "Bombeach - Coin in Ring Around High Ocean Pillar Gear #2" },
            { "1_03_00679", "Bombeach - Coin in Ring Around High Ocean Pillar Gear #3" },
            { "1_03_00683", "Bombeach - Coin in Ring Around High Ocean Pillar Gear #4" },
            { "1_03_00682", "Bombeach - Coin in Ring Around High Ocean Pillar Gear #5" },
            { "1_03_00686", "Bombeach - Coin in Ring Around High Ocean Pillar Gear #6" },
            { "1_01_00008", "Bombeach - Gear - High Ocean Pillar" },
            { "1_03_00684", "Bombeach - Coin in Ring Around High Ocean Pillar Gear #7" },
            { "1_03_00688", "Bombeach - Coin in Ring Around High Ocean Pillar Gear #8" },
            { "1_03_00687", "Bombeach - Coin in Ring Around High Ocean Pillar Gear #9" },
            { "1_03_00691", "Bombeach - Coin in Ring Around High Ocean Pillar Gear #10" },
            { "1_03_00690", "Bombeach - Coin in Ring Around High Ocean Pillar Gear #11" },
            { "1_03_00689", "Bombeach - Coin in Ring Around High Ocean Pillar Gear #12" },
            { "1_03_00567", "Bombeach - Coin on Distant High Island #1" },
            { "1_03_00566", "Bombeach - Coin on Distant High Island #2" },
            { "1_03_00565", "Bombeach - Coin on Distant High Island #3" },
            { "1_03_00570", "Bombeach - Coin on Distant High Island #4" },
            { "1_03_00569", "Bombeach - Coin on Distant High Island #5" },
            { "1_03_00568", "Bombeach - Coin on Distant High Island #6" },
            { "1_03_00573", "Bombeach - Coin on Distant High Island #7" },
            { "1_03_00572", "Bombeach - Coin on Distant High Island #8" },
            { "1_03_00571", "Bombeach - Coin on Distant High Island #9" },
            { "1_03_00580", "Bombeach - Coin on Distant High Island #10" },
            { "1_03_00579", "Bombeach - Coin on Distant High Island #11" },
            { "1_03_00578", "Bombeach - Coin on Distant High Island #12" },
            { "1_03_00576", "Bombeach - Coin on Distant High Island #13" },
            { "1_03_00575", "Bombeach - Coin on Distant High Island #14" },
            { "1_03_00574", "Bombeach - Coin on Distant High Island #15" },
            { "1_03_00583", "Bombeach - Coin on Distant High Island #16" },
            { "1_03_00582", "Bombeach - Coin on Distant High Island #17" },
            { "1_03_00581", "Bombeach - Coin on Distant High Island #18" },
            { "1_03_00586", "Bombeach - Coin on Distant High Island #19" },
            { "1_03_00585", "Bombeach - Coin on Distant High Island #20" },
            { "1_03_00584", "Bombeach - Coin on Distant High Island #21" },
            { "1_03_00589", "Bombeach - Coin on Distant High Island #22" },
            { "1_03_00588", "Bombeach - Coin on Distant High Island #23" },
            { "1_03_00587", "Bombeach - Coin on Distant High Island #24" },
        };

        [Description("Bombeach - Orange Block Bridge")]
        public static Dictionary<string, string> BombeachOrangeBlockBridge = new()
        {
            { "1_03_00600", "Bombeach - Coin on Orange Block Bridge #1" },
            { "1_03_00599", "Bombeach - Coin on Orange Block Bridge #2" },
            { "1_03_00598", "Bombeach - Coin on Orange Block Bridge #3" },
            { "1_03_00597", "Bombeach - Coin on Orange Block Bridge #4" },
            { "1_03_00596", "Bombeach - Coin on Orange Block Bridge #5" },
            { "1_03_00595", "Bombeach - Coin on Orange Block Bridge #6" },
        };

        [Description("Bombeach - Orange Block Island")]
        public static Dictionary<string, string> BombeachOrangeBlockIsland = new()
        {
            { "1_03_00695", "Bombeach - Coin Bag on Floating Orange Blocks #1" },
            { "1_03_00697", "Bombeach - Coin on Floating Orange Blocks #1" },
            { "1_03_00696", "Bombeach - Coin on Floating Orange Blocks #2" },
            { "1_03_00698", "Bombeach - Coin Bag on Floating Orange Blocks #2" },
        };

        [Description("Bombeach - Bunny Pillar")]
        public static Dictionary<string, string> BombeachBunnyPillar = new()
        {
            { "1_02_00000", "Bombeach - Bunny - On Ocean Pillar" },
        };

        [Description("Cave")]
        public static Dictionary<string, string> Cave = new()
        {
            { "1_09_00790", "Cave - Checkpoint" },
            { "1_03_00278", "Cave - Coin on First Bomb Block Bridge #1" },
            { "1_03_00277", "Cave - Coin on First Bomb Block Bridge #2" },
            { "1_03_00276", "Cave - Coin on First Bomb Block Bridge #3" },
            { "1_03_00275", "Cave - Coin on First Bomb Block Bridge #4" },
            { "1_03_00274", "Cave - Coin on First Bomb Block Bridge #5" },
            { "1_03_00272", "Cave - Coin After First Bomb Block Bridge #1" },
            { "1_03_00271", "Cave - Coin After First Bomb Block Bridge #2" },
            { "1_03_00270", "Cave - Coin After First Bomb Block Bridge #3" },
            { "1_03_00269", "Cave - Coin After First Bomb Block Bridge #4" },
            { "1_03_00268", "Cave - Coin After First Bomb Block Bridge #5" },
            { "1_03_00280", "Cave - Coin at Fork in Path #1" },
            { "1_03_00279", "Cave - Coin at Fork in Path #2" },
            { "1_03_00267", "Cave - Coin at Fork in Path #3" },
            { "1_03_00266", "Cave - Coin at Fork in Path #4" },
            { "1_03_00265", "Cave - Coin at Fork in Path #5" },
            { "1_03_00291", "Cave - Coin on Left Pathway #1" },
            { "1_03_00290", "Cave - Coin on Left Pathway #2" },
            { "1_03_00294", "Cave - Coin on Left Pathway #3" },
            { "1_03_00289", "Cave - Coin on Left Pathway #4" },
            { "1_03_00286", "Cave - Coin on Left Pathway #5" },
            { "1_03_00293", "Cave - Coin on Left Pathway #6" },
            { "1_03_00285", "Cave - Coin on Left Pathway #7" },
            { "1_03_00283", "Cave - Coin on Left Pathway #8" },
            { "1_03_00282", "Cave - Coin on Left Pathway #9" },
            { "1_03_00292", "Cave - Coin on Left Pathway #10" },
            { "1_03_00287", "Cave - Coin on Left Pathway #11" },
            { "1_03_00284", "Cave - Coin on Left Pathway #12" },
            { "1_03_00258", "Cave - Coin on Right Pathway #1" },
            { "1_03_00257", "Cave - Coin on Right Pathway #2" },
            { "1_03_00261", "Cave - Coin on Right Pathway #3" },
            { "1_03_00256", "Cave - Coin on Right Pathway #4" },
            { "1_03_00253", "Cave - Coin on Right Pathway #5" },
            { "1_03_00263", "Cave - Coin on Right Pathway #6" },
            { "1_03_00262", "Cave - Coin on Right Pathway #7" },
            { "1_03_00260", "Cave - Coin on Right Pathway #8" },
            { "1_03_00252", "Cave - Coin on Right Pathway #9" },
            { "1_03_00259", "Cave - Coin on Right Pathway #10" },
            { "1_03_00254", "Cave - Coin on Right Pathway #11" },
            { "1_03_00251", "Cave - Coin on Right Pathway #12" },
            { "1_03_00464", "Cave - Coin on Final Island #1" },
            { "1_03_00460", "Cave - Coin on Final Island #2" },
            { "1_03_00454", "Cave - Coin on Final Island #3" },
            { "1_03_00463", "Cave - Coin on Final Island #4" },
            { "1_03_00459", "Cave - Coin on Final Island #5" },
            { "1_03_00453", "Cave - Coin on Final Island #6" },
            { "1_03_00462", "Cave - Coin on Final Island #7" },
            { "1_03_00457", "Cave - Coin on Final Island #8" },
            { "1_03_00452", "Cave - Coin on Final Island #9" },
            { "1_03_00461", "Cave - Coin on Final Island #10" },
            { "1_03_00456", "Cave - Coin on Final Island #11" },
            { "1_03_00451", "Cave - Coin on Final Island #12" },
            { "1_01_00014", "Cave - Gear" },
        };

        [Description("Bombeach Hat World")]
        public static Dictionary<string, string> BombeachHatWorld = new()
        {
            { "1_07_00002", "Purchase Top Hat" },
            { "1_07_00001", "Purchase Propeller Cap" },
            { "1_07_00000", "Purchase No Hat" },
            { "1_07_00005", "Purchase Bomb Hat" },
            { "1_07_00006", "Purchase Drink Hat" },
        };

        public static Dictionary<string, string> BombeachSpecialRules = new()
        {
            { "Bombeach - Bunny - Under Mountain Hotel", "X2/J1/B1" },
        };

        #endregion

        #region Arcade Panik

        [Description("Arcade Plaza - Starting Area")]
        public static Dictionary<string, string> ArcadePlazaStartingArea = new()
        {
            { string.Empty, nameof(ArcadePlazaStartingArea) + " - !PLACEHOLDER!" },
        };

        [Description("Arcade Plaza - Outskirts")]
        public static Dictionary<string, string> ArcadePlazaOutskirts = new()
        {
            { "4_03_00157", "Arcade Plaza - Coin on Arcade Roof #1" },
            { "4_03_00152", "Arcade Plaza - Coin on Arcade Roof #2" },
            { "4_03_00148", "Arcade Plaza - Coin on Arcade Roof #3" },
            { "4_03_00158", "Arcade Plaza - Coin on Arcade Roof #4" },
            { "4_03_00153", "Arcade Plaza - Coin on Arcade Roof #5" },
            { "4_03_00149", "Arcade Plaza - Coin on Arcade Roof #6" },
            { "4_03_00154", "Arcade Plaza - Chest on Arcade Roof" },
            { "4_03_00159", "Arcade Plaza - Coin on Arcade Roof #7" },
            { "4_03_00155", "Arcade Plaza - Coin on Arcade Roof #8" },
            { "4_03_00150", "Arcade Plaza - Coin on Arcade Roof #9" },
            { "4_03_00160", "Arcade Plaza - Coin on Arcade Roof #10" },
            { "4_03_00156", "Arcade Plaza - Coin on Arcade Roof #11" },
            { "4_03_00151", "Arcade Plaza - Coin on Arcade Roof #12" },
            { "4_03_00011", "Arcade Plaza - Coin on Track Ramp Left #1" },
            { "4_03_00080", "Arcade Plaza - Coin on Track Ramp Left #2" },
            { "4_03_00082", "Arcade Plaza - Coin on Track Ramp Left #3" },
            { "4_03_00088", "Arcade Plaza - Coin on Track Ramp Left #4" },
            { "4_03_00090", "Arcade Plaza - Coin on Track Ramp Left #5" },
            { "4_03_00042", "Arcade Plaza - Coin on Inner Track Ring Left #1" },
            { "4_03_00038", "Arcade Plaza - Coin on Inner Track Ring Left #2" },
            { "4_03_00034", "Arcade Plaza - Coin on Inner Track Ring Left #3" },
            { "4_03_00030", "Arcade Plaza - Coin on Inner Track Ring Left #4" },
            { "4_03_00026", "Arcade Plaza - Coin on Inner Track Ring Left #5" },
            { "4_03_00022", "Arcade Plaza - Coin on Inner Track Ring Left #6" },
            { "4_03_00018", "Arcade Plaza - Coin on Inner Track Ring Left #7" },
            { "4_03_00014", "Arcade Plaza - Coin Bag on Inner Track Ring Left" },
            { "4_03_00041", "Arcade Plaza - Coin Bag on Outer Track Ring Left" },
            { "4_03_00037", "Arcade Plaza - Coin on Outer Track Ring Left #1" },
            { "4_03_00033", "Arcade Plaza - Coin on Outer Track Ring Left #2" },
            { "4_03_00029", "Arcade Plaza - Coin on Outer Track Ring Left #3" },
            { "4_03_00025", "Arcade Plaza - Coin on Outer Track Ring Left #4" },
            { "4_03_00021", "Arcade Plaza - Coin on Outer Track Ring Left #5" },
            { "4_03_00017", "Arcade Plaza - Coin on Outer Track Ring Left #6" },
            { "4_03_00013", "Arcade Plaza - Coin on Outer Track Ring Left #7" },
            { "4_03_00045", "Arcade Plaza - Coin Bag on Inner Track Ring Back #1" },
            { "4_03_00046", "Arcade Plaza - Coin on Inner Track Ring Back #1" },
            { "4_03_00047", "Arcade Plaza - Coin on Inner Track Ring Back #2" },
            { "4_03_00048", "Arcade Plaza - Coin on Inner Track Ring Back #3" },
            { "4_03_00049", "Arcade Plaza - Coin on Inner Track Ring Back #4" },
            { "4_03_00050", "Arcade Plaza - Coin on Inner Track Ring Back #5" },
            { "4_03_00051", "Arcade Plaza - Coin Bag on Inner Track Ring Back #2" },
            { "4_03_00052", "Arcade Plaza - Coin on Inner Track Ring Back #6" },
            { "4_03_00053", "Arcade Plaza - Coin on Inner Track Ring Back #7" },
            { "4_03_00054", "Arcade Plaza - Coin on Inner Track Ring Back #8" },
            { "4_03_00055", "Arcade Plaza - Coin on Inner Track Ring Back #9" },
            { "4_03_00056", "Arcade Plaza - Coin on Inner Track Ring Back #10" },
            { "4_03_00057", "Arcade Plaza - Coin Bag on Inner Track Ring Back #3" },
            { "4_03_00058", "Arcade Plaza - Coin Bag on Outer Track Ring Back #1" },
            { "4_03_00059", "Arcade Plaza - Coin on Outer Track Ring Back #1" },
            { "4_03_00060", "Arcade Plaza - Coin on Outer Track Ring Back #2" },
            { "4_03_00061", "Arcade Plaza - Coin on Outer Track Ring Back #3" },
            { "4_03_00062", "Arcade Plaza - Coin on Outer Track Ring Back #4" },
            { "4_03_00063", "Arcade Plaza - Coin on Outer Track Ring Back #5" },
            { "4_03_00064", "Arcade Plaza - Coin Bag on Outer Track Ring Back #2" },
            { "4_03_00065", "Arcade Plaza - Coin on Outer Track Ring Back #6" },
            { "4_03_00066", "Arcade Plaza - Coin on Outer Track Ring Back #7" },
            { "4_03_00067", "Arcade Plaza - Coin on Outer Track Ring Back #8" },
            { "4_03_00068", "Arcade Plaza - Coin on Outer Track Ring Back #9" },
            { "4_03_00069", "Arcade Plaza - Coin on Outer Track Ring Back #10" },
            { "4_03_00070", "Arcade Plaza - Coin Bag on Outer Track Ring Back #3" },
            { "4_03_00012", "Arcade Plaza - Coin on Track Ramp Right #1" },
            { "4_03_00081", "Arcade Plaza - Coin on Track Ramp Right #2" },
            { "4_03_00083", "Arcade Plaza - Coin on Track Ramp Right #3" },
            { "4_03_00089", "Arcade Plaza - Coin on Track Ramp Right #4" },
            { "4_03_00091", "Arcade Plaza - Coin on Track Ramp Right #5" },
            { "4_03_00043", "Arcade Plaza - Coin on Inner Track Ring Right #1" },
            { "4_03_00039", "Arcade Plaza - Coin on Inner Track Ring Right #2" },
            { "4_03_00035", "Arcade Plaza - Coin on Inner Track Ring Right #3" },
            { "4_03_00031", "Arcade Plaza - Coin on Inner Track Ring Right #4" },
            { "4_03_00027", "Arcade Plaza - Coin on Inner Track Ring Right #5" },
            { "4_03_00023", "Arcade Plaza - Coin on Inner Track Ring Right #6" },
            { "4_03_00019", "Arcade Plaza - Coin on Inner Track Ring Right #7" },
            { "4_03_00015", "Arcade Plaza - Coin Bag on Inner Track Ring Right" },
            { "4_03_00044", "Arcade Plaza - Coin Bag on Outer Track Ring Right" },
            { "4_03_00040", "Arcade Plaza - Coin on Outer Track Ring Right #1" },
            { "4_03_00036", "Arcade Plaza - Coin on Outer Track Ring Right #2" },
            { "4_03_00032", "Arcade Plaza - Coin on Outer Track Ring Right #3" },
            { "4_03_00028", "Arcade Plaza - Coin on Outer Track Ring Right #4" },
            { "4_03_00024", "Arcade Plaza - Coin on Outer Track Ring Right #5" },
            { "4_03_00020", "Arcade Plaza - Coin on Outer Track Ring Right #6" },
            { "4_03_00016", "Arcade Plaza - Coin on Outer Track Ring Right #7" },
        };

        [Description("Arcade Panik Hat World")]
        public static Dictionary<string, string> ArcadePanikHatWorld = new()
        {
            { "4_07_00002", "Purchase Top Hat" },
            { "4_07_00001", "Purchase Propeller Cap" },
            { "4_07_00000", "Purchase No Hat" },
            { "4_07_00012", "Purchase Slot Machine Hat" },
            { "4_07_00011", "Purchase Joystick Hat" },
        };

        [Description("Arcade Panik - Starting Area")]
        public static Dictionary<string, string> ArcadePanikStartingArea = new()
        {
            { "4_03_00101", "Arcade Panik - Coin by Big Bowling #1" },
            { "4_03_00102", "Arcade Panik - Coin by Big Bowling #2" },
            { "4_03_00103", "Arcade Panik - Coin by Big Bowling #3" },
            { "4_03_00104", "Arcade Panik - Coin by Big Bowling #4" },
            { "4_03_00105", "Arcade Panik - Coin by Big Bowling #5" },
            { "4_03_00092", "Arcade Panik - Coin by Rental Shoes #1" },
            { "4_03_00093", "Arcade Panik - Coin by Rental Shoes #2" },
            { "4_03_00094", "Arcade Panik - Coin by Rental Shoes #3" },
            { "4_03_00095", "Arcade Panik - Coin by Rental Shoes #4" },
            { "4_03_00096", "Arcade Panik - Coin by Rental Shoes #5" },
            { "4_03_00097", "Arcade Panik - Coin by Rental Shoes #6" },
            { "4_03_00098", "Arcade Panik - Coin by Rental Shoes #7" },
            { "4_03_00099", "Arcade Panik - Coin by Rental Shoes #8" },
            { "4_03_00100", "Arcade Panik - Coin by Rental Shoes #9" },
            { "4_03_00106", "Arcade Panik - Coin in Big Bowling Center Lane #1" },
            { "4_03_00107", "Arcade Panik - Coin in Big Bowling Center Lane #2" },
            { "4_03_00108", "Arcade Panik - Coin in Big Bowling Center Lane #3" },
            { "4_03_00109", "Arcade Panik - Coin in Big Bowling Center Lane #4" },
            { "4_03_00110", "Arcade Panik - Coin in Big Bowling Center Lane #5" },
            { "4_01_00001", "Arcade Panik - Gear - Big Bowling Center Lane Strike" },
            { "4_03_00112", "Arcade Panik - Coin on Left Side of Big Bowling Lanes #1" },
            { "4_03_00114", "Arcade Panik - Coin on Left Side of Big Bowling Lanes #2" },
            { "4_03_00116", "Arcade Panik - Coin on Left Side of Big Bowling Lanes #3" },
            { "4_03_00118", "Arcade Panik - Coin on Left Side of Big Bowling Lanes #4" },
            { "4_03_00120", "Arcade Panik - Coin on Left Side of Big Bowling Lanes #5" },
            { "4_03_00111", "Arcade Panik - Coin on Right Side of Big Bowling Lanes #1" },
            { "4_03_00113", "Arcade Panik - Coin on Right Side of Big Bowling Lanes #2" },
            { "4_03_00115", "Arcade Panik - Coin on Right Side of Big Bowling Lanes #3" },
            { "4_03_00117", "Arcade Panik - Coin on Right Side of Big Bowling Lanes #4" },
            { "4_03_00119", "Arcade Panik - Coin on Right Side of Big Bowling Lanes #5" },
            { "4_03_00077", "Arcade Panik - Coin Behind Big Bowling Lanes #1" },
            { "4_03_00076", "Arcade Panik - Coin Behind Big Bowling Lanes #2" },
            { "4_03_00075", "Arcade Panik - Coin Behind Big Bowling Lanes #3" },
            { "4_03_00074", "Arcade Panik - Coin Behind Big Bowling Lanes #4" },
            { "4_03_00073", "Arcade Panik - Coin Behind Big Bowling Lanes #5" },
            { "4_03_00072", "Arcade Panik - Coin Behind Big Bowling Lanes #6" },
            { "4_03_00071", "Arcade Panik - Coin Behind Big Bowling Lanes #7" },
            { "4_03_00010", "Arcade Panik - Coin on Ramp Behind Big Bowling #1" },
            { "4_03_00078", "Arcade Panik - Coin on Ramp Behind Big Bowling #2" },
            { "4_03_00084", "Arcade Panik - Coin on Ramp Behind Big Bowling #3" },
            { "4_03_00125", "Arcade Panik - Coin on Ramp Behind Big Bowling #4" },
            { "4_03_00132", "Arcade Panik - Coin on Ramp Behind Big Bowling #5" },
            { "4_03_00133", "Arcade Panik - Coin on Ramp Behind Big Bowling #6" },
            { "4_03_00134", "Arcade Panik - Coin on Ramp Behind Big Bowling #7" },
            { "4_03_00135", "Arcade Panik - Coin on Ramp Behind Big Bowling #8" },
            { "4_03_00130", "Arcade Panik - Coin on Ramp Behind Big Bowling #9" },
            { "4_01_00021", "Arcade Panik - Gear - Under Purple Bridge to Big Bowling" },
            { "4_21_00001", "Arcade Panik - Cheese Under Purple Bridge to Big Bowling" },
            { "4_09_00065", "Arcade Panik - Checkpoint Near Big Bowling" },
            { "4_01_00012", "Arcade Panik - Gear - Above Center Island" },
            { "4_21_00004", "Arcade Panik - Cheese on Center Island Near Psycho Taxi Cartridge" },
            { "4_01_00022", "Arcade Panik - Gear - Crazy Ballz Short Strike" },
            { "4_03_00279", "Arcade Panik - Coin on Switch Overlooking Crazy Ballz Long Strike #1" },
            { "4_03_00287", "Arcade Panik - Coin on Switch Overlooking Crazy Ballz Long Strike #2" },
            { "4_03_00290", "Arcade Panik - Coin Bag on Switch Overlooking Crazy Ballz Long Strike #1" },
            { "4_03_00292", "Arcade Panik - Coin Bag on Switch Overlooking Crazy Ballz Long Strike #2" },
            { "4_01_00014", "Arcade Panik - Gear - Crazy Ballz Long Strike" },
            { "4_03_00141", "Arcade Panik - Coin on Crazy Ballz Path #1" },
            { "4_03_00142", "Arcade Panik - Coin on Crazy Ballz Path #2" },
            { "4_03_00143", "Arcade Panik - Coin on Crazy Ballz Path #3" },
            { "4_03_00144", "Arcade Panik - Coin on Crazy Ballz Path #4" },
            { "4_03_00145", "Arcade Panik - Coin on Crazy Ballz Path #5" },
            { "4_03_00146", "Arcade Panik - Coin on Crazy Ballz Path #6" },
            { "4_03_00147", "Arcade Panik - Coin on Crazy Ballz Path #7" },
            { "4_03_00280", "Arcade Panik - Coin on Crazy Ballz Final Switch #1" },
            { "4_03_00288", "Arcade Panik - Coin on Crazy Ballz Final Switch #2" },
            { "4_03_00291", "Arcade Panik - Coin on Crazy Ballz Final Switch #3" },
            { "4_03_00293", "Arcade Panik - Coin on Crazy Ballz Final Switch #4" },
            { "4_03_00294", "Arcade Panik - Coin on Crazy Ballz Final Switch #5" },
            { "4_01_00015", "Arcade Panik - Gear - Crazy Ballz Left Prize" },
            { "4_01_00019", "Arcade Panik - Gear - Crazy Ballz Middle Prize" },
            { "4_01_00004", "Arcade Panik - Gear - Crazy Ballz Right Prize" },
            { "4_03_00178", "Arcade Panik - Coin Near Go-Karts Entrance #1" },
            { "4_03_00177", "Arcade Panik - Coin Near Go-Karts Entrance #2" },
            { "4_03_00176", "Arcade Panik - Coin Near Go-Karts Entrance #3" },
            { "4_03_00175", "Arcade Panik - Coin Near Go-Karts Entrance #4" },
            { "4_03_00174", "Arcade Panik - Coin Near Go-Karts Entrance #5" },
            { "4_03_00173", "Arcade Panik - Coin on Go-Karts Path #1" },
            { "4_03_00172", "Arcade Panik - Coin on Go-Karts Path #2" },
            { "4_03_00171", "Arcade Panik - Coin on Go-Karts Path #3" },
            { "4_03_00170", "Arcade Panik - Coin on Go-Karts Path #4" },
            { "4_03_00169", "Arcade Panik - Coin on Go-Karts Path #5" },
            { "4_03_00164", "Arcade Panik - Coin on Go-Karts Ramp to Switch #1" },
            { "4_03_00165", "Arcade Panik - Coin on Go-Karts Ramp to Switch #2" },
            { "4_03_00166", "Arcade Panik - Coin on Go-Karts Ramp to Switch #3" },
            { "4_03_00186", "Arcade Panik - Coin on Go-Karts Ramp to Switch #4" },
            { "4_03_00187", "Arcade Panik - Coin on Go-Karts Ramp to Switch #5" },
            { "4_03_00190", "Arcade Panik - Coin on Go-Karts Ramp to Switch #6" },
            { "4_03_00192", "Arcade Panik - Coin on Go-Karts Ramp to Switch #7" },
            { "4_03_00191", "Arcade Panik - Coin on Go-Karts Switch #1" },
            { "4_03_00201", "Arcade Panik - Coin on Go-Karts Switch #2" },
            { "4_03_00204", "Arcade Panik - Coin on Go-Karts Switch #3" },
            { "4_03_00247", "Arcade Panik - Coin on Go-Karts Switch #4" },
            { "4_03_00260", "Arcade Panik - Coin on Go-Karts Switch #5" },
            { "4_01_00020", "Arcade Panik - Gear - Go-Karts Strike" },
            { "4_03_00140", "Arcade Panik - Coin on Go-Karts Curved Ramp #1" },
            { "4_03_00139", "Arcade Panik - Coin on Go-Karts Curved Ramp #2" },
            { "4_03_00138", "Arcade Panik - Coin on Go-Karts Curved Ramp #3" },
            { "4_03_00137", "Arcade Panik - Coin on Go-Karts Curved Ramp #4" },
            { "4_03_00136", "Arcade Panik - Coin on Go-Karts Curved Ramp #5" },
            { "4_09_00415", "Arcade Panik - Checkpoint by Go-Karts" },
            { "4_03_00220", "Arcade Panik - Coin Before Go-Karts Obstacle Course #1" },
            { "4_03_00221", "Arcade Panik - Coin Before Go-Karts Obstacle Course #2" },
            { "4_03_00222", "Arcade Panik - Coin Before Go-Karts Obstacle Course #3" },
            { "4_03_00223", "Arcade Panik - Coin Before Go-Karts Obstacle Course #4" },
            { "4_03_00224", "Arcade Panik - Coin Before Go-Karts Obstacle Course #5" },
            { "4_03_00179", "Arcade Panik - Coin on Path to Arcade Zone #1" },
            { "4_03_00180", "Arcade Panik - Coin on Path to Arcade Zone #2" },
            { "4_03_00181", "Arcade Panik - Coin on Path to Arcade Zone #3" },
            { "4_03_00182", "Arcade Panik - Coin on Path to Arcade Zone #4" },
            { "4_03_00183", "Arcade Panik - Coin on Path to Arcade Zone #5" },
            { "4_01_00013", "Arcade Panik - Gear - Right Switch Path" },
            { "4_03_00188", "Arcade Panik - Coin on Button Before Arcade Zone #1" },
            { "4_03_00193", "Arcade Panik - Coin on Button Before Arcade Zone #2" },
            { "4_03_00202", "Arcade Panik - Coin on Button Before Arcade Zone #3" },
            { "4_03_00225", "Arcade Panik - Coin on Button Before Arcade Zone #4" },
            { "4_03_00251", "Arcade Panik - Coin on Button Before Arcade Zone #5" },
            { "4_03_00189", "Arcade Panik - Coin on Floor Button in Arcade Zone #1" },
            { "4_03_00194", "Arcade Panik - Coin on Floor Button in Arcade Zone #2" },
            { "4_03_00203", "Arcade Panik - Coin on Floor Button in Arcade Zone #3" },
            { "4_03_00226", "Arcade Panik - Coin on Floor Button in Arcade Zone #4" },
            { "4_03_00252", "Arcade Panik - Coin on Floor Button in Arcade Zone #5" },
            { "4_03_00244", "Arcade Panik - Coin on Right Arcade Machine Row in Arcade Zone #1" },
            { "4_03_00243", "Arcade Panik - Coin on Right Arcade Machine Row in Arcade Zone #2" },
            { "4_03_00242", "Arcade Panik - Coin on Right Arcade Machine Row in Arcade Zone #3" },
            { "4_03_00241", "Arcade Panik - Coin on Right Arcade Machine Row in Arcade Zone #4" },
            { "4_03_00240", "Arcade Panik - Coin on Right Arcade Machine Row in Arcade Zone #5" },
            { "4_03_00239", "Arcade Panik - Coin on Right Arcade Machine Row in Arcade Zone #6" },
            { "4_03_00238", "Arcade Panik - Coin Bag on Right Arcade Machine Row in Arcade Zone" },
            { "4_03_00212", "Arcade Panik - Coin on Left Arcade Machine Row in Arcade Zone #1" },
            { "4_03_00211", "Arcade Panik - Coin on Left Arcade Machine Row in Arcade Zone #2" },
            { "4_03_00210", "Arcade Panik - Coin on Left Arcade Machine Row in Arcade Zone #3" },
            { "4_03_00209", "Arcade Panik - Coin on Left Arcade Machine Row in Arcade Zone #4" },
            { "4_03_00208", "Arcade Panik - Coin on Left Arcade Machine Row in Arcade Zone #5" },
            { "4_03_00207", "Arcade Panik - Coin on Left Arcade Machine Row in Arcade Zone #6" },
            { "4_03_00206", "Arcade Panik - Coin Bag on Left Arcade Machine Row in Arcade Zone" },
            { "4_03_00227", "Arcade Panik - Coin Bag on Center Arcade Machine in Arcade Zone #1" },
            { "4_03_00253", "Arcade Panik - Coin Bag on Center Arcade Machine in Arcade Zone #2" },
            { "4_01_00016", "Arcade Panik - Gear - Arcade Zone Left Bomb Block Cage" },
            { "4_01_00007", "Arcade Panik - Gear - Arcade Zone Right Bomb Block Cage" },
            { "4_03_00228", "Arcade Panik - Coin on First Button Pillar in Arcade Zone #1" },
            { "4_03_00254", "Arcade Panik - Coin on First Button Pillar in Arcade Zone #2" },
            { "4_03_00264", "Arcade Panik - Coin on First Button Pillar in Arcade Zone #3" },
            { "4_03_00273", "Arcade Panik - Coin on First Button Pillar in Arcade Zone #4" },
            { "4_03_00284", "Arcade Panik - Coin Bag on First Button Pillar in Arcade Zone" },
            { "4_03_00217", "Arcade Panik - Coin on Second Button Pillar in Arcade Zone #1" },
            { "4_03_00248", "Arcade Panik - Coin on Second Button Pillar in Arcade Zone #2" },
            { "4_03_00261", "Arcade Panik - Coin on Second Button Pillar in Arcade Zone #3" },
            { "4_03_00270", "Arcade Panik - Coin on Second Button Pillar in Arcade Zone #4" },
            { "4_03_00283", "Arcade Panik - Coin Bag on Second Button Pillar in Arcade Zone" },
            { "4_03_00232", "Arcade Panik - Coin on Third Button Pillar in Arcade Zone #1" },
            { "4_03_00258", "Arcade Panik - Coin on Third Button Pillar in Arcade Zone #2" },
            { "4_03_00268", "Arcade Panik - Coin on Third Button Pillar in Arcade Zone #3" },
            { "4_03_00277", "Arcade Panik - Coin on Third Button Pillar in Arcade Zone #4" },
            { "4_03_00286", "Arcade Panik - Coin Bag on Third Button Pillar in Arcade Zone" },
            { "4_03_00229", "Arcade Panik - Coin on Fourth Button Pillar in Arcade Zone #1" },
            { "4_03_00255", "Arcade Panik - Coin on Fourth Button Pillar in Arcade Zone #2" },
            { "4_03_00265", "Arcade Panik - Coin Bag on Fourth Button Pillar in Arcade Zone #1" },
            { "4_03_00274", "Arcade Panik - Coin Bag on Fourth Button Pillar in Arcade Zone #2" },
            { "4_01_00006", "Arcade Panik - Gear - Button Pillar in Arcade Zone" },
            { "4_03_00213", "Arcade Panik - Coin on Back Arcade Machine Row in Arcade Zone #1" },
            { "4_03_00214", "Arcade Panik - Coin on Back Arcade Machine Row in Arcade Zone #2" },
            { "4_03_00215", "Arcade Panik - Coin on Back Arcade Machine Row in Arcade Zone #3" },
            { "4_03_00216", "Arcade Panik - Coin on Back Arcade Machine Row in Arcade Zone #4" },
            { "4_03_00218", "Arcade Panik - Coin on Back Arcade Machine Row in Arcade Zone #5" },
            { "4_03_00219", "Arcade Panik - Coin on Back Arcade Machine Row in Arcade Zone #6" },
            { "4_03_00230", "Arcade Panik - Coin Bag on Back Arcade Machine Row in Arcade Zone" },
            { "4_03_00231", "Arcade Panik - Coin on Back Arcade Machine Row in Arcade Zone #7" },
            { "4_03_00233", "Arcade Panik - Coin on Back Arcade Machine Row in Arcade Zone #8" },
            { "4_03_00234", "Arcade Panik - Coin on Back Arcade Machine Row in Arcade Zone #9" },
            { "4_03_00235", "Arcade Panik - Coin on Back Arcade Machine Row in Arcade Zone #10" },
            { "4_03_00236", "Arcade Panik - Coin on Back Arcade Machine Row in Arcade Zone #11" },
            { "4_03_00237", "Arcade Panik - Coin on Back Arcade Machine Row in Arcade Zone #12" },
            { "4_03_00256", "Arcade Panik - Coin on First Button Pillar Past Arcade Zone #1" },
            { "4_03_00266", "Arcade Panik - Coin on First Button Pillar Past Arcade Zone #2" },
            { "4_03_00275", "Arcade Panik - Coin on First Button Pillar Past Arcade Zone #3" },
            { "4_03_00249", "Arcade Panik - Coin on Second Button Pillar Past Arcade Zone #1" },
            { "4_03_00262", "Arcade Panik - Coin on Second Button Pillar Past Arcade Zone #2" },
            { "4_03_00271", "Arcade Panik - Coin on Second Button Pillar Past Arcade Zone #3" },
            { "4_03_00259", "Arcade Panik - Coin on Third Button Pillar Past Arcade Zone #1" },
            { "4_03_00269", "Arcade Panik - Coin on Third Button Pillar Past Arcade Zone #2" },
            { "4_03_00278", "Arcade Panik - Coin on Third Button Pillar Past Arcade Zone #3" },
            { "4_03_00250", "Arcade Panik - Coin on Fourth Button Pillar Past Arcade Zone #1" },
            { "4_03_00263", "Arcade Panik - Coin on Fourth Button Pillar Past Arcade Zone #2" },
            { "4_03_00272", "Arcade Panik - Coin on Fourth Button Pillar Past Arcade Zone #3" },
            { "4_03_00257", "Arcade Panik - Coin on Fifth Button Pillar Past Arcade Zone #1" },
            { "4_03_00267", "Arcade Panik - Coin on Fifth Button Pillar Past Arcade Zone #2" },
            { "4_03_00276", "Arcade Panik - Coin on Fifth Button Pillar Past Arcade Zone #3" },
            { "4_01_00005", "Arcade Panik - Gear - Button Pillar Past Arcade Zone" },
            { "4_03_00348", "Arcade Panik - Coin on Arcade Zone Wall #1" },
            { "4_03_00347", "Arcade Panik - Coin on Arcade Zone Wall #2" },
            { "4_03_00346", "Arcade Panik - Coin on Arcade Zone Wall #3" },
            { "4_03_00345", "Arcade Panik - Coin on Arcade Zone Wall #4" },
            { "4_03_00344", "Arcade Panik - Coin on Arcade Zone Wall #5" },
            { "4_03_00343", "Arcade Panik - Coin Bag on Arcade Zone Wall #1" },
            { "4_02_00002", "Arcade Panik - Bunny - On Arcade Zone Wall" },
            { "4_03_00341", "Arcade Panik - Coin Bag on Arcade Zone Wall #2" },
            { "4_03_00340", "Arcade Panik - Coin on Arcade Zone Wall #6" },
            { "4_03_00339", "Arcade Panik - Coin on Arcade Zone Wall #7" },
            { "4_03_00338", "Arcade Panik - Coin on Arcade Zone Wall #8" },
            { "4_03_00337", "Arcade Panik - Coin on Arcade Zone Wall #9" },
            { "4_03_00336", "Arcade Panik - Coin on Arcade Zone Wall #10" },
            { "4_21_00003", "Arcade Panik - Cheese in Arcade Zone" },
            { "4_21_00002", "Arcade Panik - Cheese on Go-Karts Track" },
            { "4_21_00000", "Arcade Panik - Cheese in Crazy Ballz Area" },
            //{ "4_20_99999", "Arcade Panik - Psycho Taxi Cartridge" }, // Irrelevant to this, placed by special handling
            // Special Rules
            { "4_01_00018", "Arcade Panik - Gear - Left Switch Path" },
            { "4_01_00017", "Arcade Panik - Gear - Green Pipe Above Big Bowling Back Door" },
            { "4_03_00205", "Arcade Panik - Chest Inside Go-Karts Bowling Ball Pipe" },
            { "4_02_00000", "Arcade Panik - Bunny - Above Go-Karts Bowling Ball Pipe" },
            { "4_01_00008", "Arcade Panik - Gear - Go-Karts Obstacle Course" },
            { "4_01_00023", "Arcade Panik - Gear - Alcove Under Pinball Entrance" },
            { "4_03_00281", "Arcade Panik - Chest Inside Crazy Ballz Bowling Ball Pipe #1" },
            { "4_03_00369", "Arcade Panik - Chest Inside Crazy Ballz Bowling Ball Pipe #2" },
            { "4_03_00353", "Arcade Panik - Safe on Crazy Ballz Pipe" },
            { "4_02_00001", "Arcade Panik - Bunny - Above Crazy Ballz Pachinko" },
        };

        [Description("Arcade Panik - Ledge Above Big Bowling Door")]
        public static Dictionary<string, string> ArcadePanikBowlingAlleyLedge = new()
        {
            { "4_03_00200", "Arcade Panik - Coin on Ledge Above Big Bowling Door #1" },
            { "4_03_00198", "Arcade Panik - Coin on Ledge Above Big Bowling Door #2" },
            { "4_03_00199", "Arcade Panik - Coin on Ledge Above Big Bowling Door #3" },
            { "4_03_00196", "Arcade Panik - Coin on Ledge Above Big Bowling Door #4" },
            { "4_03_00197", "Arcade Panik - Coin on Ledge Above Big Bowling Door #5" },
            { "4_01_00003", "Arcade Panik - Gear - On Ledge Above Big Bowling Door" },
        };

        [Description("Arcade Panik - Expert 1 or Jump")]
        public static Dictionary<string, string> ArcadePanikExpert1Jump = new()
        {
            { "4_03_00005", "Arcade Panik - Chest on Crazy Ballz Green Pipes #1" },
            { "4_03_00009", "Arcade Panik - Chest on Crazy Ballz Green Pipes #2" },
            { "4_03_00167", "Arcade Panik - Chest Behind Arcade Zone Entrance Left Arcade Machine" },
            { "4_03_00185", "Arcade Panik - Chest Behind Arcade Zone Entrance Right Arcade Machine" },
            { "4_03_00006", "Arcade Panik - Chest on Big Bowling Green Pipes" },
            { "4_03_00007", "Arcade Panik - Chest on Arcade Zone Green Pipes" },
            { "4_03_00008", "Arcade Panik - Chest on Go-Karts Green Pipes #1" },
            { "4_03_00079", "Arcade Panik - Chest on Go-Karts Green Pipes #2" },
            { "4_03_00131", "Arcade Panik - Chest on Go-Karts Green Pipes #3" },
        };

        [Description("Arcade Panik - Outside Pinball Door")]
        public static Dictionary<string, string> ArcadePanikPinballArea = new()
        {
            { "4_03_00335", "Arcade Panik - Coin Outside Pinball Entrance #1" },
            { "4_03_00334", "Arcade Panik - Coin Outside Pinball Entrance #2" },
            { "4_03_00333", "Arcade Panik - Coin Outside Pinball Entrance #3" },
            { "4_03_00332", "Arcade Panik - Coin Outside Pinball Entrance #4" },
            { "4_03_00331", "Arcade Panik - Coin Outside Pinball Entrance #5" },
            { "4_03_00357", "Arcade Panik - Coin on Arcade Machine Left of Pinball Entrance #1" },
            { "4_03_00358", "Arcade Panik - Coin Bag on Arcade Machine Left of Pinball Entrance" },
            { "4_03_00359", "Arcade Panik - Coin on Arcade Machine Left of Pinball Entrance #2" },
            { "4_03_00360", "Arcade Panik - Coin on Arcade Machine Right of Pinball Entrance #1" },
            { "4_03_00361", "Arcade Panik - Coin Bag on Arcade Machine Right of Pinball Entrance" },
            { "4_03_00362", "Arcade Panik - Coin on Arcade Machine Right of Pinball Entrance #2" },
        };

        [Description("Arcade Panik - Upper Race Track")]
        public static Dictionary<string, string> ArcadePanikRaceTrackArea = new()
        {
            { "4_03_00382", "Arcade Panik - Coin on Race Track Above Pinball Entrance #1" },
            { "4_03_00381", "Arcade Panik - Coin on Race Track Above Pinball Entrance #2" },
            { "4_03_00380", "Arcade Panik - Coin on Race Track Above Pinball Entrance #3" },
            { "4_03_00385", "Arcade Panik - Coin on Race Track Above Pinball Entrance #4" },
            { "4_03_00384", "Arcade Panik - Coin Bag on Race Track Above Pinball Entrance" },
            { "4_03_00383", "Arcade Panik - Coin on Race Track Above Pinball Entrance #5" },
            { "4_03_00388", "Arcade Panik - Coin on Race Track Above Pinball Entrance #6" },
            { "4_03_00387", "Arcade Panik - Coin on Race Track Above Pinball Entrance #7" },
            { "4_03_00386", "Arcade Panik - Coin on Race Track Above Pinball Entrance #8" },
            { "4_03_00379", "Arcade Panik - Coin on Tire Pillar" },
            { "4_03_00324", "Arcade Panik - Coin Under Wall Pipe in Upper Race Track Area #1" },
            { "4_03_00323", "Arcade Panik - Coin Under Wall Pipe in Upper Race Track Area #2" },
            { "4_03_00322", "Arcade Panik - Coin Under Wall Pipe in Upper Race Track Area #3" },
            { "4_03_00330", "Arcade Panik - Coin Under Wall Pipe in Upper Race Track Area #4" },
            { "4_03_00329", "Arcade Panik - Coin Bag Under Wall Pipe in Upper Race Track Area #1" },
            { "4_03_00328", "Arcade Panik - Coin Under Wall Pipe in Upper Race Track Area #5" },
            { "4_03_00321", "Arcade Panik - Coin Under Wall Pipe in Upper Race Track Area #6" },
            { "4_03_00320", "Arcade Panik - Coin Under Wall Pipe in Upper Race Track Area #7" },
            { "4_03_00319", "Arcade Panik - Coin Under Wall Pipe in Upper Race Track Area #8" },
            { "4_03_00327", "Arcade Panik - Coin Under Wall Pipe in Upper Race Track Area #9" },
            { "4_03_00326", "Arcade Panik - Coin Bag Under Wall Pipe in Upper Race Track Area #2" },
            { "4_03_00325", "Arcade Panik - Coin Under Wall Pipe in Upper Race Track Area #10" },
            { "4_03_00318", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #1" },
            { "4_03_00310", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #2" },
            { "4_03_00302", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #3" },
            { "4_03_00317", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #4" },
            { "4_03_00309", "Arcade Panik - Coin Bag Under Pipe Arch in Upper Race Track Area #1" },
            { "4_03_00301", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #5" },
            { "4_03_00316", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #6" },
            { "4_03_00308", "Arcade Panik - Coin Bag Under Pipe Arch in Upper Race Track Area #2" },
            { "4_03_00300", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #7" },
            { "4_03_00315", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #8" },
            { "4_03_00307", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #9" },
            { "4_03_00299", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #10" },
            { "4_03_00314", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #11" },
            { "4_03_00306", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #12" },
            { "4_03_00298", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #13" },
            { "4_03_00313", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #14" },
            { "4_03_00305", "Arcade Panik - Coin Bag Under Pipe Arch in Upper Race Track Area #3" },
            { "4_03_00297", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #15" },
            { "4_03_00312", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #16" },
            { "4_03_00304", "Arcade Panik - Coin Bag Under Pipe Arch in Upper Race Track Area #4" },
            { "4_03_00296", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #17" },
            { "4_03_00311", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #18" },
            { "4_03_00303", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #19" },
            { "4_03_00295", "Arcade Panik - Coin Under Pipe Arch in Upper Race Track Area #20" },
        };

        [Description("Arcade Panik - Tire Pillars")]
        public static Dictionary<string, string> ArcadePanikTirePillars = new()
        {
            { "4_03_00378", "Arcade Panik - Coin Bag on Tire Pillar" },
            { "4_03_00377", "Arcade Panik - Chest on Tire Pillar" },
            { "4_01_00024", "Arcade Panik - Gear - On Tire Pillar" },
        };

        [Description("Arcade Panik - Cliff Above Crazy Ballz")]
        public static Dictionary<string, string> ArcadePanikCliffAboveCrazyBallz = new()
        {
            { "4_03_00371", "Arcade Panik - Coin Bag on Cliff in Crazy Ballz #1" },
            { "4_03_00372", "Arcade Panik - Coin Bag on Cliff in Crazy Ballz #2" },
            { "4_03_00373", "Arcade Panik - Chest on Cliff in Crazy Ballz" },
            { "4_03_00374", "Arcade Panik - Coin Bag on Cliff in Crazy Ballz #3" },
            { "4_03_00375", "Arcade Panik - Coin Bag on Cliff in Crazy Ballz #4" },
            { "4_03_00366", "Arcade Panik - Coin on Cliff in Crazy Ballz #1" },
            { "4_03_00367", "Arcade Panik - Coin Bag on Cliff in Crazy Ballz #5" },
            { "4_03_00368", "Arcade Panik - Coin on Cliff in Crazy Ballz #2" },
            { "4_03_00363", "Arcade Panik - Coin on Cliff in Crazy Ballz #3" },
            { "4_03_00364", "Arcade Panik - Coin Bag on Cliff in Crazy Ballz #6" },
            { "4_03_00365", "Arcade Panik - Coin on Cliff in Crazy Ballz #4" },
            { "4_03_00354", "Arcade Panik - Coin on Cliff in Crazy Ballz #5" },
            { "4_03_00355", "Arcade Panik - Coin Bag on Cliff in Crazy Ballz #7" },
            { "4_03_00356", "Arcade Panik - Coin on Cliff in Crazy Ballz #6" },
            { "4_03_00349", "Arcade Panik - Coin on Cliff in Crazy Ballz #7" },
            { "4_03_00350", "Arcade Panik - Coin Bag on Cliff in Crazy Ballz #8" },
            { "4_03_00351", "Arcade Panik - Coin on Cliff in Crazy Ballz #8" },
        };

        [Description("Flipper - Starting Area")]
        public static Dictionary<string, string> FlipperStartingArea = new()
        {
            { "4_03_00456", "Flipper - Coin on Ledge at Start #1" },
            { "4_03_00458", "Flipper - Coin on Ledge at Start #2" },
            { "4_03_00460", "Flipper - Coin on Ledge at Start #3" },
            { "4_03_00462", "Flipper - Coin Bag on Ledge at Start #1" },
            { "4_03_00464", "Flipper - Coin on Ledge at Start #4" },
            { "4_03_00455", "Flipper - Coin on Ledge at Start #5" },
            { "4_03_00457", "Flipper - Coin on Ledge at Start #6" },
            { "4_03_00459", "Flipper - Coin on Ledge at Start #7" },
            { "4_03_00461", "Flipper - Coin Bag on Ledge at Start #2" },
            { "4_03_00463", "Flipper - Coin on Ledge at Start #8" },
            { "4_03_00454", "Flipper - Coin Bag on Bumper at Start" },
            { "4_03_00452", "Flipper - Coin on Bumper at Start #1" },
            { "4_03_00451", "Flipper - Coin on Bumper at Start #2" },
            { "4_03_00450", "Flipper - Coin on Bumper at Start #3" },
            { "4_03_00449", "Flipper - Coin on Bumper at Start #4" },
            { "4_03_00448", "Flipper - Coin on Bumper at Start #5" },
            { "4_03_00447", "Flipper - Coin on Bumper at Start #6" },
            { "4_03_00446", "Flipper - Coin on Bumper at Start #7" },
            { "4_01_00009", "Flipper - Gear - Under Ledge at Start" },
            { "4_01_00010", "Flipper - Gear - Falling from Start" },
            { "4_03_00129", "Flipper - Coin on Track After Starting Pit #1" },
            { "4_03_00128", "Flipper - Coin on Track After Starting Pit #2" },
            { "4_03_00127", "Flipper - Coin on Track After Starting Pit #3" },
            { "4_03_00126", "Flipper - Coin on Track After Starting Pit #4" },
            { "4_03_00124", "Flipper - Coin on Track After Starting Pit #5" },
            { "4_03_00123", "Flipper - Coin on Track After Starting Pit #6" },
            { "4_03_00122", "Flipper - Coin on Track After Starting Pit #7" },
            { "4_03_00121", "Flipper - Coin on Track After Starting Pit #8" },
            { "4_09_00740", "Flipper - Checkpoint" },
        };

        [Description("Flipper - Path to the End")]
        public static Dictionary<string, string> FlipperLaterArea = new()
        {
            { "4_01_00002", "Flipper - Gear - Bumper on Outside of Entrance Tower" },
            { "4_03_00436", "Flipper - Coin Surrounding Gear After Ramps #1" },
            { "4_03_00430", "Flipper - Coin Surrounding Gear After Ramps #2" },
            { "4_03_00423", "Flipper - Coin Surrounding Gear After Ramps #3" },
            { "4_03_00437", "Flipper - Coin Surrounding Gear After Ramps #4" },
            { "4_03_00431", "Flipper - Coin Surrounding Gear After Ramps #5" },
            { "4_03_00424", "Flipper - Coin Surrounding Gear After Ramps #6" },
            { "4_03_00438", "Flipper - Coin Surrounding Gear After Ramps #7" },
            { "4_03_00432", "Flipper - Coin Bag Surrounding Gear After Ramps #1" },
            { "4_03_00425", "Flipper - Coin Surrounding Gear After Ramps #8" },
            { "4_03_00439", "Flipper - Coin Surrounding Gear After Ramps #9" },
            { "4_01_00011", "Flipper - Gear - After Ramps" },
            { "4_03_00426", "Flipper - Coin Surrounding Gear After Ramps #10" },
            { "4_03_00440", "Flipper - Coin Surrounding Gear After Ramps #11" },
            { "4_03_00433", "Flipper - Coin Bag Surrounding Gear After Ramps #2" },
            { "4_03_00427", "Flipper - Coin Surrounding Gear After Ramps #12" },
            { "4_03_00441", "Flipper - Coin Surrounding Gear After Ramps #13" },
            { "4_03_00434", "Flipper - Coin Surrounding Gear After Ramps #14" },
            { "4_03_00428", "Flipper - Coin Surrounding Gear After Ramps #15" },
            { "4_03_00442", "Flipper - Coin Surrounding Gear After Ramps #16" },
            { "4_03_00435", "Flipper - Coin Surrounding Gear After Ramps #17" },
            { "4_03_00429", "Flipper - Coin Surrounding Gear After Ramps #18" },
            { "4_01_00000", "Flipper - Gear - Final Bumper Bounces" },
        };

        [Description("Flipper - Upper Area (EXPERTS ONLY)")]
        public static Dictionary<string, string> FlipperUpperArea = new()
        {
            { "4_03_00421", "Flipper - Coin on Outside of Entrance Tower #1" },
            { "4_03_00410", "Flipper - Coin on Outside of Entrance Tower #2" },
            { "4_03_00399", "Flipper - Coin on Outside of Entrance Tower #3" },
            { "4_03_00420", "Flipper - Coin on Outside of Entrance Tower #4" },
            { "4_03_00409", "Flipper - Coin on Outside of Entrance Tower #5" },
            { "4_03_00398", "Flipper - Coin on Outside of Entrance Tower #6" },
            { "4_03_00419", "Flipper - Coin on Outside of Entrance Tower #7" },
            { "4_03_00408", "Flipper - Coin on Outside of Entrance Tower #8" },
            { "4_03_00397", "Flipper - Coin on Outside of Entrance Tower #9" },
            { "4_03_00418", "Flipper - Coin on Outside of Entrance Tower #10" },
            { "4_03_00407", "Flipper - Coin on Outside of Entrance Tower #11" },
            { "4_03_00396", "Flipper - Coin on Outside of Entrance Tower #12" },
            { "4_03_00417", "Flipper - Coin on Outside of Entrance Tower #13" },
            { "4_03_00406", "Flipper - Coin Bag on Outside of Entrance Tower #1" },
            { "4_03_00395", "Flipper - Coin on Outside of Entrance Tower #14" },
            { "4_03_00416", "Flipper - Coin on Outside of Entrance Tower #15" },
            { "4_03_00405", "Flipper - Coin Bag on Outside of Entrance Tower #2" },
            { "4_03_00394", "Flipper - Coin on Outside of Entrance Tower #16" },
            { "4_03_00415", "Flipper - Coin on Outside of Entrance Tower #17" },
            { "4_03_00404", "Flipper - Coin Bag on Outside of Entrance Tower #3" },
            { "4_03_00393", "Flipper - Coin on Outside of Entrance Tower #18" },
            { "4_03_00414", "Flipper - Coin on Outside of Entrance Tower #19" },
            { "4_03_00403", "Flipper - Coin on Outside of Entrance Tower #20" },
            { "4_03_00392", "Flipper - Coin on Outside of Entrance Tower #21" },
            { "4_03_00413", "Flipper - Coin on Outside of Entrance Tower #22" },
            { "4_03_00402", "Flipper - Coin on Outside of Entrance Tower #23" },
            { "4_03_00391", "Flipper - Coin on Outside of Entrance Tower #24" },
            { "4_03_00412", "Flipper - Coin on Outside of Entrance Tower #25" },
            { "4_03_00401", "Flipper - Coin on Outside of Entrance Tower #26" },
            { "4_03_00390", "Flipper - Coin on Outside of Entrance Tower #27" },
            { "4_03_00411", "Flipper - Coin on Outside of Entrance Tower #28" },
            { "4_03_00400", "Flipper - Coin on Outside of Entrance Tower #29" },
            { "4_03_00389", "Flipper - Coin on Outside of Entrance Tower #30" },
        };

        public static Dictionary<string, string> ArcadePanikSpecialRules = new()
        {
            { "Arcade Panik - Gear - Left Switch Path", "X1/B1/J1" },
            { "Arcade Panik - Chest Inside Go-Karts Bowling Ball Pipe", "X2/J1 | X1+B1" }, // Can explosion jump off the nearby car with good timing
            { "Arcade Panik - Bunny - Above Go-Karts Bowling Ball Pipe", "B2+J1 | B1+J2 | X1+B1 & X3/J1" },
            { "Arcade Panik - Gear - Green Pipe Above Big Bowling Back Door", $"B1/J1 | X1 & {{{GetDescription(nameof(ArcadePanikPinballArea))}}}" },
            { "Arcade Panik - Gear - Alcove Under Pinball Entrance", $"X1/B1/J1 & {{{GetDescription(nameof(ArcadePanikPinballArea))}}}" },
            { "Arcade Panik - Gear - Go-Karts Obstacle Course", "X1/J1" },
            { "Arcade Panik - Chest Inside Crazy Ballz Bowling Ball Pipe #1", "J2 | X2+J1" },
            { "Arcade Panik - Chest Inside Crazy Ballz Bowling Ball Pipe #2", $"J2 | J1 & {{{GetDescription(nameof(ArcadePanikCliffAboveCrazyBallz))}}}" },
            { "Arcade Panik - Safe on Crazy Ballz Pipe", "B1 & X1/J1 | B2" },
            { "Arcade Panik - Bunny - Above Crazy Ballz Pachinko", "B2 & X1/J1 | X3/J1 & X2+B1" }

        };

        #endregion

        #region Pizza Time

        [Description("Pizza Time - Starting Area")]
        public static Dictionary<string, string> PizzaTimeStartingArea = new()
        {
            { "2_03_00075", "Pizza Time - Coin on Road at Start #1" },
            { "2_03_00074", "Pizza Time - Coin on Road at Start #2" },
            { "2_03_00073", "Pizza Time - Coin on Road at Start #3" },
            { "2_03_00072", "Pizza Time - Coin on Road at Start #4" },
            { "2_03_00071", "Pizza Time - Coin on Road at Start #5" },
            { "2_21_00005", "Pizza Time - Cheese Near Hat World" },
            { "2_03_00069", "Pizza Time - Coin on Path Behind Hat World #1" },
            { "2_03_00067", "Pizza Time - Coin on Path Behind Hat World #2" },
            { "2_03_00065", "Pizza Time - Coin on Path Behind Hat World #3" },
            { "2_03_00064", "Pizza Time - Coin on Path Behind Hat World #4" },
            { "2_03_00063", "Pizza Time - Coin on Path Behind Hat World #5" },
            { "2_03_00057", "Pizza Time - Coin on Path Behind Plateau on First Main Island #1" },
            { "2_03_00055", "Pizza Time - Coin on Path Behind Plateau on First Main Island #2" },
            { "2_03_00054", "Pizza Time - Coin on Path Behind Plateau on First Main Island #3" },
            { "2_03_00053", "Pizza Time - Coin on Path Behind Plateau on First Main Island #4" },
            { "2_03_00052", "Pizza Time - Coin on Path Behind Plateau on First Main Island #5" },
            { "2_03_00051", "Pizza Time - Coin on Path Behind Plateau on First Main Island #6" },
            { "2_03_00050", "Pizza Time - Coin on Path Behind Plateau on First Main Island #7" },
            { "2_03_00044", "Pizza Time - Coin on Path Behind Plateau on First Main Island #8" },
            { "2_03_00043", "Pizza Time - Coin on Path Behind Plateau on First Main Island #9" },
            { "2_03_00041", "Pizza Time - Coin on Path Behind Plateau on First Main Island #10" },
            { "2_03_00037", "Pizza Time - Coin on Path Behind Plateau on First Main Island #11" },
            { "2_03_00031", "Pizza Time - Coin on Path Behind Plateau on First Main Island #12" },
            { "2_03_00070", "Pizza Time - Coin on Road After Hat World #1" },
            { "2_03_00068", "Pizza Time - Coin on Road After Hat World #2" },
            { "2_03_00066", "Pizza Time - Coin on Road After Hat World #3" },
            { "2_03_00059", "Pizza Time - Coin on Roof Near First Oil Pump #1" },
            { "2_03_00076", "Pizza Time - Coin on Roof Near First Oil Pump #2" },
            { "2_03_00089", "Pizza Time - Coin on Roof Near First Oil Pump #3" },
            { "2_03_00062", "Pizza Time - Coin on Road After First Oil Pump #1" },
            { "2_03_00061", "Pizza Time - Coin on Road After First Oil Pump #2" },
            { "2_03_00060", "Pizza Time - Coin on Road After First Oil Pump #3" },
            { "2_03_00058", "Pizza Time - Coin on Road After First Oil Pump #4" },
            { "2_03_00056", "Pizza Time - Coin on Road After First Oil Pump #5" },
            { "2_03_00045", "Pizza Time - Coin on Road Before First Hill #1" },
            { "2_03_00046", "Pizza Time - Coin on Road Before First Hill #2" },
            { "2_03_00047", "Pizza Time - Coin on Road Before First Hill #3" },
            { "2_03_00048", "Pizza Time - Coin on Road Before First Hill #4" },
            { "2_03_00049", "Pizza Time - Coin on Road Before First Hill #5" },
            { "2_21_00003", "Pizza Time - Cheese on Top of First Hill" },
            { "2_03_00279", "Pizza Time - Coin Near House on Top of First Hill #1" },
            { "2_03_00278", "Pizza Time - Coin Near House on Top of First Hill #2" },
            { "2_03_00277", "Pizza Time - Coin Bag Near House on Top of First Hill" },
            { "2_03_00276", "Pizza Time - Coin on Road Before First Checkpoint #1" },
            { "2_03_00275", "Pizza Time - Coin on Road Before First Checkpoint #2" },
            { "2_03_00274", "Pizza Time - Coin on Road Before First Checkpoint #3" },
            { "2_03_00273", "Pizza Time - Coin on Road Before First Checkpoint #4" },
            { "2_03_00272", "Pizza Time - Coin on Road Before First Checkpoint #5" },
            { "2_09_00090", "Pizza Time - Checkpoint on First Bridge" },
            { "2_03_00266", "Pizza Time - Coin on Road After First Checkpoint #1" },
            { "2_03_00263", "Pizza Time - Coin on Road After First Checkpoint #2" },
            { "2_03_00260", "Pizza Time - Coin on Road After First Checkpoint #3" },
            { "2_03_00258", "Pizza Time - Coin on Road After First Checkpoint #4" },
            { "2_03_00256", "Pizza Time - Coin on Road After First Checkpoint #5" },
            { "2_03_00232", "Pizza Time - Coin Surrounding Timer Before Orange Block Bridge #1" },
            { "2_03_00229", "Pizza Time - Coin Surrounding Timer Before Orange Block Bridge #2" },
            { "2_03_00233", "Pizza Time - Coin Surrounding Timer Before Orange Block Bridge #3" },
            { "2_03_00224", "Pizza Time - Coin Surrounding Timer Before Orange Block Bridge #4" },
            { "2_03_00231", "Pizza Time - Coin Surrounding Timer Before Orange Block Bridge #5" },
            { "2_03_00225", "Pizza Time - Coin Surrounding Timer Before Orange Block Bridge #6" },
            { "2_03_00238", "Pizza Time - Coin on Road Near Second Oil Pump #1" },
            { "2_03_00237", "Pizza Time - Coin on Road Near Second Oil Pump #2" },
            { "2_03_00236", "Pizza Time - Coin on Road Near Second Oil Pump #3" },
            { "2_03_00235", "Pizza Time - Coin on Road Near Second Oil Pump #4" },
            { "2_03_00234", "Pizza Time - Coin on Road Near Second Oil Pump #5" },
            { "2_03_00254", "Pizza Time - Coin on Road Before 600° Oven #1" },
            { "2_03_00257", "Pizza Time - Coin on Road Before 600° Oven #2" },
            { "2_03_00259", "Pizza Time - Coin on Road Before 600° Oven #3" },
            { "2_03_00262", "Pizza Time - Coin on Road Before 600° Oven #4" },
            { "2_03_00265", "Pizza Time - Coin on Road Before 600° Oven #5" },
            { "2_03_00268", "Pizza Time - Coin on Road Before 600° Oven #6" },
            { "2_03_00270", "Pizza Time - Coin on Road Before 600° Oven #7" },
            { "2_03_00271", "Pizza Time - Coin Leading to 600° Oven #1" },
            { "2_03_00269", "Pizza Time - Coin Leading to 600° Oven #2" },
            { "2_03_00267", "Pizza Time - Coin Leading to 600° Oven #3" },
            { "2_03_00264", "Pizza Time - Coin Leading to 600° Oven #4" },
            { "2_03_00261", "Pizza Time - Coin Leading to 600° Oven #5" },
            { "2_21_00000", "Pizza Time - Cheese Near 600° Oven" },
            { "2_09_00500", "Pizza Time - Checkpoint Above 600° Oven" },
            { "2_03_00391", "Pizza Time - Coin on Road Before Third Oil Pump #1" },
            { "2_03_00387", "Pizza Time - Coin on Road Before Third Oil Pump #2" },
            { "2_03_00382", "Pizza Time - Coin on Road Before Third Oil Pump #3" },
            { "2_03_00378", "Pizza Time - Coin on Road Before Third Oil Pump #4" },
            { "2_03_00375", "Pizza Time - Coin on Road Before Third Oil Pump #5" },
            { "2_03_00368", "Pizza Time - Coin on Road After Third Oil Pump #1" },
            { "2_03_00367", "Pizza Time - Coin on Road After Third Oil Pump #2" },
            { "2_03_00366", "Pizza Time - Coin on Road After Third Oil Pump #3" },
            { "2_03_00365", "Pizza Time - Coin on Road After Third Oil Pump #4" },
            { "2_03_00364", "Pizza Time - Coin on Road After Third Oil Pump #5" },
            { "2_03_00352", "Pizza Time - Coin on Road Before Tiered Hill #1" },
            { "2_03_00353", "Pizza Time - Coin on Road Before Tiered Hill #2" },
            { "2_03_00354", "Pizza Time - Coin on Road Before Tiered Hill #3" },
            { "2_03_00355", "Pizza Time - Coin on Road Before Tiered Hill #4" },
            { "2_03_00356", "Pizza Time - Coin on Road Before Tiered Hill #5" },
            { "2_03_00428", "Pizza Time - Coin on Side of Road on Tiered Hill #1" },
            { "2_03_00429", "Pizza Time - Coin on Side of Road on Tiered Hill #2" },
            { "2_03_00430", "Pizza Time - Coin on Side of Road on Tiered Hill #3" },
            { "2_03_00431", "Pizza Time - Coin on Side of Road on Tiered Hill #4" },
            { "2_03_00432", "Pizza Time - Coin on Side of Road on Tiered Hill #5" },
            { "2_03_00555", "Pizza Time - Coin on Road on Boost Pad Before Final Roundabout #1" },
            { "2_03_00554", "Pizza Time - Coin on Road on Boost Pad Before Final Roundabout #2" },
            { "2_03_00553", "Pizza Time - Coin on Road on Boost Pad Before Final Roundabout #3" },
            { "2_03_00552", "Pizza Time - Coin on Road on Boost Pad Before Final Roundabout #4" },
            { "2_03_00551", "Pizza Time - Coin on Road on Boost Pad Before Final Roundabout #5" },
            { "2_03_00545", "Pizza Time - Coin on Road Near Fourth Oil Pump #1" },
            { "2_03_00544", "Pizza Time - Coin on Road Near Fourth Oil Pump #2" },
            { "2_03_00543", "Pizza Time - Coin on Road Near Fourth Oil Pump #3" },
            { "2_03_00542", "Pizza Time - Coin on Road Near Fourth Oil Pump #4" },
            { "2_03_00541", "Pizza Time - Coin on Road Near Fourth Oil Pump #5" },
            { "2_09_00520", "Pizza Time - Checkpoint on Final Roundabout" },
            { "2_03_00196", "Pizza Time - Coin on Road Under Bunny Arch #1" },
            { "2_03_00195", "Pizza Time - Coin on Road Under Bunny Arch #2" },
            { "2_03_00194", "Pizza Time - Coin on Road Under Bunny Arch #3" },
            { "2_03_00193", "Pizza Time - Coin on Road Under Bunny Arch #4" },
            { "2_03_00192", "Pizza Time - Coin on Road Under Bunny Arch #5" },
            { "2_21_00006", "Pizza Time - Cheese on Road Under Bunny Arch" },
            { "2_21_00002", "Pizza Time - Cheese Behind Tonino's Pizza" },
            { "2_03_00245", "Pizza Time - Coin Behind Second Oil Pump #1" },
            { "2_03_00248", "Pizza Time - Coin Behind Second Oil Pump #2" },
            { "2_03_00251", "Pizza Time - Coin Behind Second Oil Pump #3" },
            { "2_03_00252", "Pizza Time - Coin Behind Second Oil Pump #4" },
            { "2_03_00253", "Pizza Time - Coin Behind Second Oil Pump #5" },
            { "2_03_00025", "Pizza Time - Coin Near Pizza Possum Grafitti #1" },
            { "2_03_00024", "Pizza Time - Coin Near Pizza Possum Grafitti #2" },
            { "2_03_00335", "Pizza Time - Coin on Roof Before 600° Oven" },
            { "2_03_00249", "Pizza Time - Coin Behind 600° Oven #1" },
            { "2_03_00250", "Pizza Time - Coin Behind 600° Oven #2" },
            { "2_03_00246", "Pizza Time - Coin Behind 600° Oven #3" },
            { "2_03_00247", "Pizza Time - Coin Behind 600° Oven #4" },
            { "2_03_00243", "Pizza Time - Coin Behind 600° Oven #5" },
            { "2_03_00244", "Pizza Time - Coin Behind 600° Oven #6" },
            { "2_03_00241", "Pizza Time - Coin Behind 600° Oven #7" },
            { "2_03_00242", "Pizza Time - Coin Behind 600° Oven #8" },
            { "2_03_00239", "Pizza Time - Coin Behind 600° Oven #9" },
            { "2_03_00240", "Pizza Time - Coin Behind 600° Oven #10" },
            { "2_03_00405", "Pizza Time - Coin Near Dumpsters Near Second Checkpoint #1" },
            { "2_03_00404", "Pizza Time - Coin Near Dumpsters Near Second Checkpoint #2" },
            { "2_03_00403", "Pizza Time - Coin Near Dumpsters Near Second Checkpoint #3" },
            { "2_03_00402", "Pizza Time - Coin Near Dumpsters Near Second Checkpoint #4" },
            { "2_03_00401", "Pizza Time - Coin Near Dumpsters Near Second Checkpoint #5" },
            { "2_03_00400", "Pizza Time - Coin Near Dumpsters Near Second Checkpoint #6" },
            { "2_03_00399", "Pizza Time - Coin Near Dumpsters Near Second Checkpoint #7" },
            { "2_03_00398", "Pizza Time - Coin Near Dumpsters Near Second Checkpoint #8" },
            { "2_03_00397", "Pizza Time - Coin Near Dumpsters Near Second Checkpoint #9" },
            { "2_03_00395", "Pizza Time - Coin Near Dumpsters Near Second Checkpoint #10" },
            { "2_03_00394", "Pizza Time - Coin Near Dumpsters Near Second Checkpoint #11" },
            { "2_03_00090", "Pizza Time - Coin Behind House on First Main Island #1" },
            { "2_03_00091", "Pizza Time - Coin Behind House on First Main Island #2" },
            { "2_03_00092", "Pizza Time - Coin Behind House on First Main Island #3" },
            { "2_03_00093", "Pizza Time - Coin Behind House on First Main Island #4" },
            { "2_03_00094", "Pizza Time - Coin Behind House on First Main Island #5" },
            { "2_03_00095", "Pizza Time - Coin Bag Behind House on First Main Island" },
            { "2_03_00042", "Pizza Time - Coin in Triangle Behind Plateau Near Start #1" },
            { "2_03_00038", "Pizza Time - Coin in Triangle Behind Plateau Near Start #2" },
            { "2_03_00039", "Pizza Time - Coin in Triangle Behind Plateau Near Start #3" },
            { "2_03_00040", "Pizza Time - Coin in Triangle Behind Plateau Near Start #4" },
            { "2_03_00032", "Pizza Time - Coin in Triangle Behind Plateau Near Start #5" },
            { "2_03_00033", "Pizza Time - Coin in Triangle Behind Plateau Near Start #6" },
            { "2_03_00034", "Pizza Time - Coin in Triangle Behind Plateau Near Start #7" },
            { "2_03_00035", "Pizza Time - Coin in Triangle Behind Plateau Near Start #8" },
            { "2_03_00036", "Pizza Time - Coin in Triangle Behind Plateau Near Start #9" },
            { "2_21_00001", "Pizza Time - Cheese Near Final Roundabout" },
            { "2_03_00144", "Pizza Time - Chest on Roof on First Main Island" },
            { "2_03_00078", "Pizza Time - Coin Near Second Main Island Ocean Road #1" },
            { "2_03_00080", "Pizza Time - Coin Near Second Main Island Ocean Road #2" },
            { "2_03_00082", "Pizza Time - Coin Near Second Main Island Ocean Road #3" },
            { "2_03_00084", "Pizza Time - Coin Near Second Main Island Ocean Road #4" },
            { "2_03_00077", "Pizza Time - Coin on Second Main Island Ocean Road #1" },
            { "2_03_00079", "Pizza Time - Coin on Second Main Island Ocean Road #2" },
            { "2_03_00081", "Pizza Time - Coin on Second Main Island Ocean Road #3" },
            { "2_03_00083", "Pizza Time - Coin on Second Main Island Ocean Road #4" },
            { "2_03_00085", "Pizza Time - Coin on Second Main Island Ocean Road #5" },
            { "2_03_00087", "Pizza Time - Coin on Second Main Island Ocean Road #6" },
            { "2_03_00088", "Pizza Time - Coin on Second Main Island Ocean Road #7" },
            { "2_03_00026", "Pizza Time - Coin on Second Main Island Ocean Road #8" },
            { "2_03_00027", "Pizza Time - Coin on Second Main Island Ocean Road #9" },
            { "2_03_00028", "Pizza Time - Coin on Second Main Island Ocean Road #10" },
            { "2_03_00029", "Pizza Time - Coin on Second Main Island Ocean Road #11" },
            { "2_03_00030", "Pizza Time - Coin on Second Main Island Ocean Road #12" },
            { "2_03_00532", "Pizza Time - Coin in Center of Final Roundabout #1" },
            { "2_03_00533", "Pizza Time - Coin in Center of Final Roundabout #2" },
            { "2_03_00534", "Pizza Time - Coin in Center of Final Roundabout #3" },
            { "2_03_00528", "Pizza Time - Coin in Center of Final Roundabout #4" },
            { "2_03_00530", "Pizza Time - Coin in Center of Final Roundabout #5" },
            { "2_03_00524", "Pizza Time - Coin in Center of Final Roundabout #6" },
            { "2_03_00525", "Pizza Time - Coin in Center of Final Roundabout #7" },
            { "2_03_00526", "Pizza Time - Coin in Center of Final Roundabout #8" },
            { "2_03_00519", "Pizza Time - Coin Near Pizza King #1" },
            { "2_03_00514", "Pizza Time - Coin Near Pizza King #2" },
            { "2_03_00509", "Pizza Time - Coin Near Pizza King #3" },
            { "2_03_00518", "Pizza Time - Coin Near Pizza King #4" },
            { "2_03_00513", "Pizza Time - Coin Near Pizza King #5" },
            { "2_03_00508", "Pizza Time - Coin Near Pizza King #6" },
            { "2_03_00517", "Pizza Time - Coin Near Pizza King #7" },
            { "2_03_00512", "Pizza Time - Coin Near Pizza King #8" },
            { "2_03_00507", "Pizza Time - Coin Near Pizza King #9" },
            { "2_03_00516", "Pizza Time - Coin Near Pizza King #10" },
            { "2_03_00511", "Pizza Time - Coin Near Pizza King #11" },
            { "2_03_00506", "Pizza Time - Coin Near Pizza King #12" },
            { "2_03_00515", "Pizza Time - Coin Near Pizza King #13" },
            { "2_03_00510", "Pizza Time - Coin Near Pizza King #14" },
            { "2_03_00505", "Pizza Time - Coin Near Pizza King #15" },
            { "2_03_00499", "Pizza Time - Coin on the Pizza King's Path #1" },
            { "2_03_00498", "Pizza Time - Coin on the Pizza King's Path #2" },
            { "2_03_00497", "Pizza Time - Coin on the Pizza King's Path #3" },
            { "2_03_00496", "Pizza Time - Coin on the Pizza King's Path #4" },
            { "2_03_00495", "Pizza Time - Coin on the Pizza King's Path #5" },
            { "2_03_00494", "Pizza Time - Coin on the Pizza King's Path #6" },
            { "2_03_00493", "Pizza Time - Coin on the Pizza King's Path #7" },
            { "2_03_00540", "Pizza Time - Coin Behind Houses Right of Final Roundabout #1" },
            { "2_03_00539", "Pizza Time - Coin Behind Houses Right of Final Roundabout #2" },
            { "2_03_00538", "Pizza Time - Coin Behind Houses Right of Final Roundabout #3" },
            { "2_03_00537", "Pizza Time - Coin Behind Houses Right of Final Roundabout #4" },
            { "2_03_00536", "Pizza Time - Coin Behind Houses Right of Final Roundabout #5" },
            { "2_03_00531", "Pizza Time - Coin Behind Houses Right of Final Roundabout #6" },
            { "2_03_00527", "Pizza Time - Coin Behind Houses Right of Final Roundabout #7" },
            { "2_03_00523", "Pizza Time - Coin Behind Houses Right of Final Roundabout #8" },
            { "2_03_00522", "Pizza Time - Coin Behind Houses Right of Final Roundabout #9" },
            { "2_03_00521", "Pizza Time - Coin Behind Houses Right of Final Roundabout #10" },
            { "2_03_00388", "Pizza Time - Coin Behind Tonino's Pizza #1" },
            { "2_03_00383", "Pizza Time - Coin Behind Tonino's Pizza #2" },
            { "2_03_00389", "Pizza Time - Coin Behind Tonino's Pizza #3" },
            { "2_03_00384", "Pizza Time - Coin Behind Tonino's Pizza #4" },
            { "2_03_00390", "Pizza Time - Coin Behind Tonino's Pizza #5" },
            { "2_03_00379", "Pizza Time - Coin Behind Tonino's Pizza #6" },
            { "2_03_00385", "Pizza Time - Coin Behind Tonino's Pizza #7" },
            { "2_03_00380", "Pizza Time - Coin Behind Tonino's Pizza #8" },
            { "2_03_00386", "Pizza Time - Coin Behind Tonino's Pizza #9" },
            { "2_03_00376", "Pizza Time - Coin Behind Tonino's Pizza #10" },
            { "2_03_00381", "Pizza Time - Coin Behind Tonino's Pizza #11" },
            { "2_03_00377", "Pizza Time - Coin Behind Tonino's Pizza #12" },
            { "2_03_00374", "Pizza Time - Coin Behind Tonino's Pizza #13" },
            { "2_03_00372", "Pizza Time - Coin Behind Tonino's Pizza #14" },
            { "2_03_00371", "Pizza Time - Coin Behind Tonino's Pizza #15" },
            { "2_03_00370", "Pizza Time - Coin Behind Tonino's Pizza #16" },
            { "2_03_00369", "Pizza Time - Coin Behind Tonino's Pizza #17" },
            { "2_03_00549", "Pizza Time - Coin Behind Houses Left Before Final Roundabout #1" },
            { "2_03_00548", "Pizza Time - Coin Behind Houses Left Before Final Roundabout #2" },
            { "2_03_00547", "Pizza Time - Coin Behind Houses Left Before Final Roundabout #3" },
            { "2_03_00472", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #1" },
            { "2_03_00471", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #2" },
            { "2_03_00470", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #3" },
            { "2_03_00469", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #4" },
            { "2_03_00468", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #5" },
            { "2_03_00467", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #6" },
            { "2_03_00466", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #7" },
            { "2_03_00465", "Pizza Time - Coin Bag on Plateau Behind Tonino's Pizza" },
            { "2_03_00464", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #8" },
            { "2_03_00463", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #9" },
            { "2_03_00462", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #10" },
            { "2_03_00461", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #11" },
            { "2_03_00460", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #12" },
            { "2_03_00459", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #13" },
            { "2_03_00458", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #14" },
            { "2_03_00446", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #15" },
            { "2_03_00445", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #16" },
            { "2_03_00444", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #17" },
            { "2_03_00439", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #18" },
            { "2_03_00440", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #19" },
            { "2_03_00441", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #20" },
            { "2_03_00442", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #21" },
            { "2_03_00443", "Pizza Time - Coin on Plateau Behind Tonino's Pizza #22" },
            { "2_03_00481", "Pizza Time - Coin on Roof Next to Tonino's Pizza #1" },
            { "2_03_00483", "Pizza Time - Coin on Roof Next to Tonino's Pizza #2" },
            { "2_03_00482", "Pizza Time - Coin on Roof Next to Tonino's Pizza #3" },
            { "2_03_00480", "Pizza Time - Coin on Roof Next to Tonino's Pizza #4" },
            { "2_03_00585", "Pizza Time - Coin on Roof Right Before Final Roundabout #1" },
            { "2_03_00584", "Pizza Time - Coin on Roof Right Before Final Roundabout #2" },
            { "2_03_00588", "Pizza Time - Coin on Roof Right Before Final Roundabout #3" },
            { "2_03_00593", "Pizza Time - Coin on Roof Right Before Final Roundabout #4" },
            { "2_03_00191", "Pizza Time - Coin Behind Second Island Mountain #1" },
            { "2_03_00190", "Pizza Time - Coin Behind Second Island Mountain #2" },
            { "2_03_00189", "Pizza Time - Coin Behind Second Island Mountain #3" },
            { "2_03_00188", "Pizza Time - Coin Behind Second Island Mountain #4" },
            { "2_03_00187", "Pizza Time - Coin Behind Second Island Mountain #5" },
            { "2_03_00186", "Pizza Time - Coin Behind Second Island Mountain #6" },
            { "2_03_00185", "Pizza Time - Coin Behind Second Island Mountain #7" },
            { "2_03_00180", "Pizza Time - Coin Behind Second Island Mountain #8" },
            { "2_03_00175", "Pizza Time - Coin Behind Second Island Mountain #9" },
            { "2_03_00184", "Pizza Time - Coin Behind Second Island Mountain #10" },
            { "2_03_00179", "Pizza Time - Coin Behind Second Island Mountain #11" },
            { "2_03_00174", "Pizza Time - Coin Behind Second Island Mountain #12" },
            { "2_03_00183", "Pizza Time - Coin Behind Second Island Mountain #13" },
            { "2_03_00178", "Pizza Time - Coin Behind Second Island Mountain #14" },
            { "2_03_00173", "Pizza Time - Coin Behind Second Island Mountain #15" },
            { "2_03_00182", "Pizza Time - Coin Behind Second Island Mountain #16" },
            { "2_03_00177", "Pizza Time - Coin Behind Second Island Mountain #17" },
            { "2_03_00172", "Pizza Time - Coin Behind Second Island Mountain #18" },
            { "2_03_00181", "Pizza Time - Coin Behind Second Island Mountain #19" },
            { "2_03_00176", "Pizza Time - Coin Behind Second Island Mountain #20" },
            { "2_03_00171", "Pizza Time - Coin Behind Second Island Mountain #21" },
            { "2_03_00200", "Pizza Time - Coin Bag Near Bunny Arch" },
        };

        [Description("Pizza Time - Oil Pumps")]
        public static Dictionary<string, string> PizzaTimeOilPumps = new()
        {
            { "2_01_00006", "Pizza Time - Gear - First Oil Pump" },
            { "2_01_00005", "Pizza Time - Gear - Second Oil Pump" },
            { "2_01_00004", "Pizza Time - Gear - Third Oil Pump" },
            { "2_01_00003", "Pizza Time - Gear - Fourth Oil Pump" },
        };

        [Description("Pizza Time - House on First Island")]
        public static Dictionary<string, string> PizzaTimeHouseOnFirstIsland = new()
        {
            { "2_03_00161", "Pizza Time - Coin Bag on Gear House on First Main Island" },
            { "2_03_00160", "Pizza Time - Coin on Gear House on First Main Island #1" },
            { "2_03_00159", "Pizza Time - Coin on Gear House on First Main Island #2" },
            { "2_03_00158", "Pizza Time - Coin on Gear House on First Main Island #3" },
            { "2_03_00162", "Pizza Time - Coin on Gear House on First Main Island #4" },
            { "2_03_00282", "Pizza Time - Coin on Gear House on First Main Island #5" },
            { "2_03_00281", "Pizza Time - Coin on Gear House on First Main Island #6" },
            { "2_01_00012", "Pizza Time - Gear - On House on First Main Island" },
        };

        [Description("Pizza Time - Accessible Ledges")]
        public static Dictionary<string, string> PizzaTimeAccessibleLedges = new()
        {
            { "2_03_00023", "Pizza Time - Coin on Ocean Ledges Below Orange Block Bridge #1" },
            { "2_03_00022", "Pizza Time - Coin on Ocean Ledges Below Orange Block Bridge #2" },
            { "2_03_00021", "Pizza Time - Coin on Ocean Ledges Below Orange Block Bridge #3" },
            { "2_03_00020", "Pizza Time - Coin on Ocean Ledges Below Orange Block Bridge #4" },
            { "2_03_00019", "Pizza Time - Coin on Ocean Ledges Below Orange Block Bridge #5" },
            { "2_03_00009", "Pizza Time - Coin on Ocean Ledges Below Orange Block Bridge #6" },
            { "2_03_00008", "Pizza Time - Coin on Ocean Ledges Below Orange Block Bridge #7" },
            { "2_03_00007", "Pizza Time - Coin on Ocean Ledges Below Orange Block Bridge #8" },
            { "2_03_00006", "Pizza Time - Coin on Ocean Ledges Below Orange Block Bridge #9" },
            { "2_03_00005", "Pizza Time - Coin on Ocean Ledges Below Orange Block Bridge #10" },
            { "2_03_00003", "Pizza Time - Coin on Ocean Ledges Below Orange Block Bridge #11" },
            { "2_03_00004", "Pizza Time - Coin on Ocean Ledges Below Orange Block Bridge #12" },
            { "2_03_00002", "Pizza Time - Coin on Ocean Ledges Below Orange Block Bridge #13" },
            { "2_03_00000", "Pizza Time - Coin on Ocean Ledges Below Orange Block Bridge #14" },
            { "2_03_00001", "Pizza Time - Coin on Ocean Ledges Below Orange Block Bridge #15" },
            { "2_03_00011", "Pizza Time - Coin in Ocean Cove #1" },
            { "2_03_00013", "Pizza Time - Coin in Ocean Cove #2" },
            { "2_03_00018", "Pizza Time - Coin in Ocean Cove #3" },
            { "2_03_00017", "Pizza Time - Coin in Ocean Cove #4" },
            { "2_03_00016", "Pizza Time - Coin in Ocean Cove #5" },
            { "2_03_00015", "Pizza Time - Coin in Ocean Cove #6" },
            { "2_01_00001", "Pizza Time - Gear - In Ocean Cove" },
            { "2_03_00012", "Pizza Time - Coin in Ocean Cove #7" },
            { "2_03_00010", "Pizza Time - Coin in Ocean Cove #8" },
            { "2_03_00114", "Pizza Time - Coin on Cliff Path Behind Third Main Island #1" },
            { "2_03_00113", "Pizza Time - Coin on Cliff Path Behind Third Main Island #2" },
            { "2_03_00112", "Pizza Time - Coin on Cliff Path Behind Third Main Island #3" },
            { "2_03_00111", "Pizza Time - Coin on Cliff Path Behind Third Main Island #4" },
            { "2_03_00110", "Pizza Time - Coin on Cliff Path Behind Third Main Island #5" },
            { "2_03_00109", "Pizza Time - Coin on Cliff Path Behind Third Main Island #6" },
            { "2_03_00108", "Pizza Time - Coin on Cliff Path Behind Third Main Island #7" },
            { "2_03_00107", "Pizza Time - Coin on Cliff Path Behind Third Main Island #8" },
            { "2_03_00106", "Pizza Time - Coin on Cliff Path Behind Third Main Island #9" },
            { "2_03_00105", "Pizza Time - Coin on Cliff Path Behind Third Main Island #10" },
            { "2_03_00104", "Pizza Time - Coin on Cliff Path Behind Third Main Island #11" },
            { "2_03_00103", "Pizza Time - Coin on Cliff Path Behind Third Main Island #12" },
            { "2_03_00102", "Pizza Time - Coin on Cliff Path Behind Third Main Island #13" },
            { "2_03_00101", "Pizza Time - Coin on Cliff Path Behind Third Main Island #14" },
            { "2_03_00100", "Pizza Time - Coin on Cliff Path Behind Third Main Island #15" },
            { "2_03_00157", "Pizza Time - Coin on Cliff Path Behind Third Main Island #16" },
            { "2_03_00156", "Pizza Time - Coin on Cliff Path Behind Third Main Island #17" },
            { "2_03_00421", "Pizza Time - Coin on the Pizza King's Path #8" },
            { "2_03_00420", "Pizza Time - Coin on the Pizza King's Path #9" },
            { "2_03_00419", "Pizza Time - Coin on the Pizza King's Path #10" },
            { "2_03_00418", "Pizza Time - Coin on the Pizza King's Path #11" },
            { "2_03_00417", "Pizza Time - Coin on the Pizza King's Path #12" },
            { "2_03_00487", "Pizza Time - Coin Near Mario's Pizza on the Pizza King's Path #1" },
            { "2_03_00488", "Pizza Time - Coin Near Mario's Pizza on the Pizza King's Path #2" },
            { "2_03_00556", "Pizza Time - Coin Near Mario's Pizza on the Pizza King's Path #3" },
            { "2_03_00558", "Pizza Time - Coin Near Mario's Pizza on the Pizza King's Path #4" },
            { "2_03_00562", "Pizza Time - Coin Surrounding Pizza Slice Near Mario's Pizza #1" },
            { "2_03_00559", "Pizza Time - Coin Surrounding Pizza Slice Near Mario's Pizza #2" },
            { "2_03_00563", "Pizza Time - Coin Surrounding Pizza Slice Near Mario's Pizza #3" },
            { "2_03_00567", "Pizza Time - Coin Surrounding Pizza Slice Near Mario's Pizza #4" },
            { "2_03_00560", "Pizza Time - Coin Surrounding Pizza Slice Near Mario's Pizza #5" },
            { "2_03_00568", "Pizza Time - Coin Surrounding Pizza Slice Near Mario's Pizza #6" },
            { "2_03_00561", "Pizza Time - Coin Surrounding Pizza Slice Near Mario's Pizza #7" },
            { "2_03_00565", "Pizza Time - Coin Surrounding Pizza Slice Near Mario's Pizza #8" },
            { "2_03_00569", "Pizza Time - Coin Surrounding Pizza Slice Near Mario's Pizza #9" },
            { "2_03_00566", "Pizza Time - Coin Surrounding Pizza Slice Near Mario's Pizza #10" },
        };

        [Description("Pizza Time - Less Accessible Ledges")]
        public static Dictionary<string, string> PizzaTimeLessAccessibleLedges = new()
        {
            { "2_03_00438", "Pizza Time - Coin on Ledge on Fourth Main Island #1" },
            { "2_03_00437", "Pizza Time - Coin on Ledge on Fourth Main Island #2" },
            { "2_03_00436", "Pizza Time - Coin on Ledge on Fourth Main Island #3" },
            { "2_03_00435", "Pizza Time - Coin on Ledge on Fourth Main Island #4" },
            { "2_03_00434", "Pizza Time - Coin on Ledge on Fourth Main Island #5" },
            { "2_03_00426", "Pizza Time - Coin Bag on Ledge on Fourth Main Island #1" },
            { "2_03_00424", "Pizza Time - Coin Bag on Ledge on Fourth Main Island #2" },
            { "2_03_00422", "Pizza Time - Coin on Ledge on Fourth Main Island #6" },
            { "2_03_00423", "Pizza Time - Coin on Ledge on Fourth Main Island #7" },
            { "2_03_00425", "Pizza Time - Coin on Ledge on Fourth Main Island #8" },
            { "2_03_00427", "Pizza Time - Coin on Ledge on Fourth Main Island #9" },
            { "2_03_00298", "Pizza Time - Coin on Pizza Island Near Fourth Main Island #1" },
            { "2_03_00301", "Pizza Time - Coin on Pizza Island Near Fourth Main Island #2" },
            { "2_03_00299", "Pizza Time - Coin on Pizza Island Near Fourth Main Island #3" },
            { "2_03_00295", "Pizza Time - Coin on Pizza Island Near Fourth Main Island #4" },
            { "2_03_00300", "Pizza Time - Coin on Pizza Island Near Fourth Main Island #5" },
            { "2_03_00296", "Pizza Time - Coin on Pizza Island Near Fourth Main Island #6" },
            { "2_03_00293", "Pizza Time - Coin on Pizza Island Near Fourth Main Island #7" },
            { "2_03_00297", "Pizza Time - Coin on Pizza Island Near Fourth Main Island #8" },
            { "2_03_00294", "Pizza Time - Coin on Pizza Island Near Fourth Main Island #9" },
            { "2_03_00166", "Pizza Time - Coin on Cliff Path on Fourth Main Island #1" },
            { "2_03_00167", "Pizza Time - Coin on Cliff Path on Fourth Main Island #2" },
            { "2_03_00168", "Pizza Time - Coin on Cliff Path on Fourth Main Island #3" },
            { "2_03_00169", "Pizza Time - Coin on Cliff Path on Fourth Main Island #4" },
            { "2_03_00170", "Pizza Time - Coin on Cliff Path on Fourth Main Island #5" },
            { "2_03_00287", "Pizza Time - Coin on Cliff Path on Fifth Main Island #1" },
            { "2_03_00288", "Pizza Time - Coin on Cliff Path on Fifth Main Island #2" },
            { "2_03_00289", "Pizza Time - Coin on Cliff Path on Fifth Main Island #3" },
            { "2_03_00290", "Pizza Time - Coin on Cliff Path on Fifth Main Island #4" },
            { "2_03_00291", "Pizza Time - Coin on Cliff Path on Fifth Main Island #5" },
            { "2_03_00331", "Pizza Time - Coin on Cliff on Final Main Island #1" },
            { "2_03_00333", "Pizza Time - Coin on Cliff on Final Main Island #2" },
        };

        [Description("Pizza Time - Orange Block Bridge")]
        public static Dictionary<string, string> PizzaTimeOrangeBlockBridge = new()
        {
            { "2_03_00203", "Pizza Time - Coin on Orange Block Bridge #1" },
            { "2_03_00204", "Pizza Time - Coin on Orange Block Bridge #2" },
            { "2_03_00205", "Pizza Time - Coin on Orange Block Bridge #3" },
            { "2_03_00206", "Pizza Time - Coin on Orange Block Bridge #4" },
            { "2_03_00207", "Pizza Time - Coin on Orange Block Bridge #5" },
            { "2_03_00208", "Pizza Time - Coin on Orange Block Bridge #6" },
            { "2_03_00209", "Pizza Time - Coin on Orange Block Bridge #7" },
            { "2_03_00210", "Pizza Time - Coin on Orange Block Bridge #8" },
            { "2_03_00211", "Pizza Time - Coin on Orange Block Bridge #9" },
            { "2_03_00212", "Pizza Time - Coin on Orange Block Bridge #10" },
            { "2_03_00214", "Pizza Time - Coin on Orange Block Bridge #11" },
            { "2_03_00215", "Pizza Time - Coin on Orange Block Bridge #12" },
            { "2_03_00216", "Pizza Time - Coin on Orange Block Bridge #13" },
            { "2_03_00217", "Pizza Time - Coin on Orange Block Bridge #14" },
            { "2_03_00218", "Pizza Time - Coin on Orange Block Bridge #15" },
        };

        [Description("Pizza Time - Island After Orange Block Bridge")]
        public static Dictionary<string, string> PizzaTimeIslandAfterOrangeBlockBridge = new()
        {
            { "2_03_00201", "Pizza Time - Coin on Island After Orange Block Bridge #1" },
            { "2_03_00219", "Pizza Time - Coin Bag on Island After Orange Block Bridge #1" },
            { "2_03_00222", "Pizza Time - Coin on Island After Orange Block Bridge #2" },
            { "2_03_00197", "Pizza Time - Coin on Island After Orange Block Bridge #3" },
            { "2_03_00226", "Pizza Time - Coin on Island After Orange Block Bridge #4" },
            { "2_03_00198", "Pizza Time - Coin Bag on Island After Orange Block Bridge #2" },
            { "2_01_00015", "Pizza Time - Gear - On Island After Orange Block Bridge" },
            { "2_03_00227", "Pizza Time - Coin Bag on Island After Orange Block Bridge #3" },
            { "2_03_00199", "Pizza Time - Coin on Island After Orange Block Bridge #5" },
            { "2_03_00228", "Pizza Time - Coin on Island After Orange Block Bridge #6" },
            { "2_03_00202", "Pizza Time - Coin on Island After Orange Block Bridge #7" },
            { "2_03_00221", "Pizza Time - Coin Bag on Island After Orange Block Bridge #4" },
            { "2_03_00223", "Pizza Time - Coin on Island After Orange Block Bridge #8" },
        };

        [Description("Pizza Time - Ledge Left of Final Roundabout")]
        public static Dictionary<string, string> PizzaTimeLedgeLeftOfFinalRoundabout = new()
        {
            { "2_03_00577", "Pizza Time - Coin on Ledge Left of Final Roundabout #1" },
            { "2_03_00576", "Pizza Time - Coin on Ledge Left of Final Roundabout #2" },
            { "2_03_00575", "Pizza Time - Coin on Ledge Left of Final Roundabout #3" },
            { "2_03_00574", "Pizza Time - Coin on Ledge Left of Final Roundabout #4" },
            { "2_03_00573", "Pizza Time - Coin on Ledge Left of Final Roundabout #5" },
            { "2_03_00572", "Pizza Time - Coin on Ledge Left of Final Roundabout #6" },
            { "2_03_00571", "Pizza Time - Coin on Ledge Left of Final Roundabout #7" },
            { "2_03_00570", "Pizza Time - Chest on Ledge Left of Final Roundabout" },
            { "2_03_00165", "Pizza Time - Coin on Cliff Path on Final Main Island #1" },
            { "2_03_00164", "Pizza Time - Coin on Cliff Path on Final Main Island #2" },
            { "2_03_00163", "Pizza Time - Coin on Cliff Path on Final Main Island #3" },
            { "2_03_00285", "Pizza Time - Coin on Cliff Path on Final Main Island #4" },
            { "2_03_00284", "Pizza Time - Coin on Cliff Path on Final Main Island #5" },
            { "2_03_00151", "Pizza Time - Coin on Gem-Shaped Island Left of Final Main Island #1" },
            { "2_03_00150", "Pizza Time - Coin on Gem-Shaped Island Left of Final Main Island #2" },
            { "2_03_00149", "Pizza Time - Coin on Gem-Shaped Island Left of Final Main Island #3" },
            { "2_01_00002", "Pizza Time - Gear - On Gem-Shaped Island Left of Final Main Island" },
            { "2_03_00147", "Pizza Time - Coin on Gem-Shaped Island Left of Final Main Island #4" },
            { "2_03_00146", "Pizza Time - Coin on Gem-Shaped Island Left of Final Main Island #5" },
            { "2_03_00145", "Pizza Time - Coin on Gem-Shaped Island Left of Final Main Island #6" },
        };

        [Description("Pizza Time - High Ground")]
        public static Dictionary<string, string> PizzaTimeHighGround = new()
        {
            { "2_21_00004", "Pizza Time - Cheese on Plateau on First Main Island" },
            { "2_01_00013", "Pizza Time - Gear - Column on Plateau on First Main Island" },
            { "2_03_00124", "Pizza Time - Coin Next to Ramp on Plateau on First Main Island #1" },
            { "2_03_00119", "Pizza Time - Coin Next to Ramp on Plateau on First Main Island #2" },
            { "2_03_00123", "Pizza Time - Coin Next to Ramp on Plateau on First Main Island #3" },
            { "2_03_00118", "Pizza Time - Coin Next to Ramp on Plateau on First Main Island #4" },
            { "2_03_00122", "Pizza Time - Coin Next to Ramp on Plateau on First Main Island #5" },
            { "2_03_00117", "Pizza Time - Coin Next to Ramp on Plateau on First Main Island #6" },
            { "2_03_00121", "Pizza Time - Coin Next to Ramp on Plateau on First Main Island #7" },
            { "2_03_00116", "Pizza Time - Coin Next to Ramp on Plateau on First Main Island #8" },
            { "2_03_00120", "Pizza Time - Coin Next to Ramp on Plateau on First Main Island #9" },
            { "2_03_00115", "Pizza Time - Coin Next to Ramp on Plateau on First Main Island #10" },
            { "2_03_00136", "Pizza Time - Coin Behind Ramp on Plateau on First Main Island #1" },
            { "2_03_00132", "Pizza Time - Coin Behind Ramp on Plateau on First Main Island #2" },
            { "2_03_00128", "Pizza Time - Coin Behind Ramp on Plateau on First Main Island #3" },
            { "2_03_00135", "Pizza Time - Coin Behind Ramp on Plateau on First Main Island #4" },
            { "2_03_00127", "Pizza Time - Coin Behind Ramp on Plateau on First Main Island #5" },
            { "2_03_00134", "Pizza Time - Coin Behind Ramp on Plateau on First Main Island #6" },
            { "2_03_00126", "Pizza Time - Coin Behind Ramp on Plateau on First Main Island #7" },
            { "2_03_00133", "Pizza Time - Coin Behind Ramp on Plateau on First Main Island #8" },
            { "2_03_00129", "Pizza Time - Coin Behind Ramp on Plateau on First Main Island #9" },
            { "2_03_00125", "Pizza Time - Coin Behind Ramp on Plateau on First Main Island #10" },
            { "2_03_00343", "Pizza Time - Coin on Highest Column on Plateau on First Main Island #1" },
            { "2_03_00340", "Pizza Time - Coin on Highest Column on Plateau on First Main Island #2" },
            { "2_03_00346", "Pizza Time - Coin on Highest Column on Plateau on First Main Island #3" },
            { "2_03_00342", "Pizza Time - Coin on Highest Column on Plateau on First Main Island #4" },
            { "2_03_00339", "Pizza Time - Coin on Highest Column on Plateau on First Main Island #5" },
            { "2_03_00348", "Pizza Time - Coin on Highest Column on Plateau on First Main Island #6" },
            { "2_03_00345", "Pizza Time - Coin on Highest Column on Plateau on First Main Island #7" },
            { "2_03_00341", "Pizza Time - Coin on Highest Column on Plateau on First Main Island #8" },
            { "2_03_00347", "Pizza Time - Coin on Highest Column on Plateau on First Main Island #9" },
            { "2_03_00344", "Pizza Time - Coin on Highest Column on Plateau on First Main Island #10" },
            { "2_03_00323", "Pizza Time - Coin on Middle Column on Plateau on First Main Island #1" },
            { "2_03_00326", "Pizza Time - Coin on Middle Column on Plateau on First Main Island #2" },
            { "2_03_00322", "Pizza Time - Coin on Middle Column on Plateau on First Main Island #3" },
            { "2_03_00325", "Pizza Time - Coin on Middle Column on Plateau on First Main Island #4" },
            { "2_03_00328", "Pizza Time - Coin on Middle Column on Plateau on First Main Island #5" },
            { "2_03_00324", "Pizza Time - Coin on Middle Column on Plateau on First Main Island #6" },
            { "2_03_00327", "Pizza Time - Coin on Middle Column on Plateau on First Main Island #7" },
            { "2_03_00351", "Pizza Time - Chest on House on Top of First Hill" },
            { "2_03_00413", "Pizza Time - Coin Bag on Spire on Top of First Hill" },
            { "2_03_00305", "Pizza Time - Coin on House Near Bunny Arch #1" },
            { "2_03_00306", "Pizza Time - Coin on House Near Bunny Arch #2" },
            { "2_03_00329", "Pizza Time - Coin on House Near Bunny Arch #3" },
            { "2_03_00334", "Pizza Time - Coin on House Near Bunny Arch #4" },
            { "2_03_00349", "Pizza Time - Coin Bag on House Near Bunny Arch" },
            { "2_01_00014", "Pizza Time - Gear - On 400° Oven" },
            { "2_03_00396", "Pizza Time - Coin Bag on House Near Morco's Pizza" },
            { "2_01_00008", "Pizza Time - Gear - On 600° Oven" },
            { "2_03_00586", "Pizza Time - Coin Bag on Roof Left Before Final Roundabout" },
            { "2_03_00589", "Pizza Time - Coin Bag on Roof Left in Final Roundabout" },
            { "2_03_00590", "Pizza Time - Coin Bag on Roof Right in Final Roundabout" },
            { "2_02_00002", "Pizza Time - Bunny - Above Final Roundabout" },
            { "2_03_00618", "Pizza Time - Chest on 900° Oven" },
            { "2_03_00608", "Pizza Time - Coin on Mario's Pizza #1" },
            { "2_03_00615", "Pizza Time - Coin on Mario's Pizza #2" },
            { "2_03_00490", "Pizza Time - Coin Behind Mountain on the Pizza King's Path #1" },
            { "2_03_00491", "Pizza Time - Coin Behind Mountain on the Pizza King's Path #2" },
            { "2_03_00492", "Pizza Time - Coin Behind Mountain on the Pizza King's Path #3" },
            { "2_03_00501", "Pizza Time - Coin Behind Mountain on the Pizza King's Path #4" },
            { "2_03_00502", "Pizza Time - Coin Behind Mountain on the Pizza King's Path #5" },
            { "2_03_00503", "Pizza Time - Coin Behind Mountain on the Pizza King's Path #6" },
            { "2_03_00309", "Pizza Time - Coin on Island Between First and Third Main Islands #1" },
            { "2_03_00312", "Pizza Time - Coin on Island Between First and Third Main Islands #2" },
            { "2_03_00308", "Pizza Time - Coin on Island Between First and Third Main Islands #3" },
            { "2_03_00311", "Pizza Time - Coin on Island Between First and Third Main Islands #4" },
            { "2_03_00316", "Pizza Time - Coin on Island Between First and Third Main Islands #5" },
            { "2_03_00310", "Pizza Time - Coin on Island Between First and Third Main Islands #6" },
            { "2_03_00315", "Pizza Time - Coin on Island Between First and Third Main Islands #7" },
            { "2_03_00314", "Pizza Time - Coin on Island Between First and Third Main Islands #8" },
            { "2_03_00319", "Pizza Time - Coin on Island Between First and Third Main Islands #9" },
            { "2_03_00313", "Pizza Time - Coin on Island Between First and Third Main Islands #10" },
            { "2_03_00318", "Pizza Time - Coin on Island Between First and Third Main Islands #11" },
            { "2_03_00321", "Pizza Time - Coin on Island Between First and Third Main Islands #12" },
            { "2_03_00317", "Pizza Time - Coin on Island Between First and Third Main Islands #13" },
            { "2_03_00320", "Pizza Time - Coin on Island Between First and Third Main Islands #14" },
            { "2_03_00362", "Pizza Time - Coin on Island Between Second and Final Main Islands #1" },
            { "2_03_00359", "Pizza Time - Coin on Island Between Second and Final Main Islands #2" },
            { "2_03_00363", "Pizza Time - Coin on Island Between Second and Final Main Islands #3" },
            { "2_03_00360", "Pizza Time - Coin on Island Between Second and Final Main Islands #4" },
            { "2_03_00357", "Pizza Time - Coin on Island Between Second and Final Main Islands #5" },
            { "2_03_00361", "Pizza Time - Coin on Island Between Second and Final Main Islands #6" },
            { "2_03_00358", "Pizza Time - Coin on Island Between Second and Final Main Islands #7" },
            { "2_03_00393", "Pizza Time - Coin Bag on Roof Before 600° Oven" },
        };

        [Description("Pizza Time - Second Main Island Mountain Lower")]
        public static Dictionary<string, string> PizzaTimeSecondMainIslandMountainLow = new()
        {
            { "2_03_00330", "Pizza Time - Coin on Morco's Pizza Roof #1" },
            { "2_03_00336", "Pizza Time - Coin on Morco's Pizza Roof #2" },
            { "2_03_00337", "Pizza Time - Coin on Morco's Pizza Roof #3" },
            { "2_03_00338", "Pizza Time - Coin on Morco's Pizza Roof #4" },
            { "2_03_00350", "Pizza Time - Coin on Morco's Pizza Roof #5" },
            { "2_03_00392", "Pizza Time - Coin on Morco's Pizza Roof #6" },
            { "2_03_00412", "Pizza Time - Coin Bag on Morco's Pizza Roof" },
            { "2_02_00001", "Pizza Time - Bunny - Under Arch on Second Main Island" },
            { "2_03_00581", "Pizza Time - Coin on Bunny Arch #1" },
            { "2_03_00582", "Pizza Time - Coin on Bunny Arch #2" },
            { "2_03_00583", "Pizza Time - Coin on Bunny Arch #3" },
            { "2_03_00448", "Pizza Time - Coin on Second Main Island Mountain #1" },
            { "2_03_00453", "Pizza Time - Coin on Second Main Island Mountain #2" },
            { "2_03_00449", "Pizza Time - Coin on Second Main Island Mountain #3" },
            { "2_03_00454", "Pizza Time - Coin on Second Main Island Mountain #4" },
            { "2_03_00450", "Pizza Time - Coin on Second Main Island Mountain #5" },
            { "2_03_00455", "Pizza Time - Coin on Second Main Island Mountain #6" },
            { "2_03_00451", "Pizza Time - Coin on Second Main Island Mountain #7" },
            { "2_03_00456", "Pizza Time - Coin on Second Main Island Mountain #8" },
            { "2_03_00452", "Pizza Time - Coin on Second Main Island Mountain #9" },
            { "2_03_00457", "Pizza Time - Coin on Second Main Island Mountain #10" },
        };

        [Description("Pizza Time - Second Main Island Mountain Upper")]
        public static Dictionary<string, string> PizzaTimeSecondMainIslandMountain = new()
        {
            { "2_03_00609", "Pizza Time - Coin Surrounding Coin Bag on Second Main Island Mountain #1" },
            { "2_03_00610", "Pizza Time - Coin Surrounding Coin Bag on Second Main Island Mountain #2" },
            { "2_03_00611", "Pizza Time - Coin Surrounding Coin Bag on Second Main Island Mountain #3" },
            { "2_03_00612", "Pizza Time - Coin Surrounding Coin Bag on Second Main Island Mountain #4" },
            { "2_03_00613", "Pizza Time - Coin Bag on Second Main Island Mountain" },
            { "2_03_00614", "Pizza Time - Coin Surrounding Coin Bag on Second Main Island Mountain #5" },
            { "2_03_00620", "Pizza Time - Coin Surrounding Coin Bag on Second Main Island Mountain #6" },
            { "2_03_00621", "Pizza Time - Coin Surrounding Coin Bag on Second Main Island Mountain #7" },
            { "2_03_00622", "Pizza Time - Coin Surrounding Coin Bag on Second Main Island Mountain #8" },
            { "2_03_00627", "Pizza Time - Coin Near Gear on Second Main Island Mountain #1" },
            { "2_03_00632", "Pizza Time - Coin Near Gear on Second Main Island Mountain #2" },
            { "2_03_00637", "Pizza Time - Coin Near Gear on Second Main Island Mountain #3" },
            { "2_03_00640", "Pizza Time - Coin Near Gear on Second Main Island Mountain #4" },
            { "2_03_00624", "Pizza Time - Coin Near Gear on Second Main Island Mountain #5" },
            { "2_03_00628", "Pizza Time - Coin Near Gear on Second Main Island Mountain #6" },
            { "2_03_00633", "Pizza Time - Coin Near Gear on Second Main Island Mountain #7" },
            { "2_03_00638", "Pizza Time - Coin Near Gear on Second Main Island Mountain #8" },
            { "2_03_00641", "Pizza Time - Coin Near Gear on Second Main Island Mountain #9" },
            { "2_03_00625", "Pizza Time - Coin Near Gear on Second Main Island Mountain #10" },
            { "2_03_00629", "Pizza Time - Coin Near Gear on Second Main Island Mountain #11" },
            { "2_03_00634", "Pizza Time - Coin Near Gear on Second Main Island Mountain #12" },
            { "2_03_00639", "Pizza Time - Coin Near Gear on Second Main Island Mountain #13" },
            { "2_03_00626", "Pizza Time - Coin Near Gear on Second Main Island Mountain #14" },
            { "2_01_00000", "Pizza Time - Gear - On Second Main Island Mountain" },
            { "2_03_00635", "Pizza Time - Coin Near Gear on Second Main Island Mountain #15" },
            { "2_03_00631", "Pizza Time - Coin Near Gear on Second Main Island Mountain #16" },
            { "2_03_00636", "Pizza Time - Coin Near Gear on Second Main Island Mountain #17" },
        };

        [Description("Pizza Time - Bunny Island Lower")]
        public static Dictionary<string, string> PizzaTimeBunnyIslandLower = new()
        {
            { "2_02_00000", "Pizza Time - Bunny - On Tall Island Between First and Third Main Islands" },
        };

        [Description("Pizza Time - Bunny Island Upper")]
        public static Dictionary<string, string> PizzaTimeBunnyIslandUpper = new()
        {
            { "2_03_00479", "Pizza Time - Coin on Bunny Island #1" },
            { "2_03_00478", "Pizza Time - Coin on Bunny Island #2" },
            { "2_03_00477", "Pizza Time - Coin on Bunny Island #3" },
            { "2_03_00476", "Pizza Time - Chest on Bunny Island" },
            { "2_03_00475", "Pizza Time - Coin on Bunny Island #4" },
            { "2_03_00474", "Pizza Time - Coin on Bunny Island #5" },
            { "2_03_00473", "Pizza Time - Coin on Bunny Island #6" },
        };

        [Description("Pizza Time - Floating Orange Island")]
        public static Dictionary<string, string> PizzaTimeFloatingOrangeIsland = new()
        {
            { "2_03_00602", "Pizza Time - Coin on Floating Orange Block Island #1" },
            { "2_03_00605", "Pizza Time - Coin on Floating Orange Block Island #2" },
            { "2_03_00601", "Pizza Time - Coin on Floating Orange Block Island #3" },
            { "2_03_00597", "Pizza Time - Coin on Floating Orange Block Island #4" },
            { "2_03_00606", "Pizza Time - Coin on Floating Orange Block Island #5" },
            { "2_03_00604", "Pizza Time - Coin on Floating Orange Block Island #6" },
            { "2_03_00600", "Pizza Time - Safe on Floating Orange Block Island" },
            { "2_03_00596", "Pizza Time - Coin on Floating Orange Block Island #7" },
            { "2_03_00594", "Pizza Time - Coin on Floating Orange Block Island #8" },
            { "2_03_00603", "Pizza Time - Coin on Floating Orange Block Island #9" },
            { "2_03_00599", "Pizza Time - Coin on Floating Orange Block Island #10" },
            { "2_03_00595", "Pizza Time - Coin on Floating Orange Block Island #11" },
            { "2_03_00598", "Pizza Time - Coin on Floating Orange Block Island #12" },
        };

        [Description("Pizza Time - Spires Near Start")]
        public static Dictionary<string, string> PizzaTimeSpiresNearStart = new()
        {
            { "2_03_00557", "Pizza Time - Coin Bag on Spire Near Start" },
            { "2_03_00408", "Pizza Time - Coin Surrounding Chest on Spire Near Start #1" },
            { "2_03_00407", "Pizza Time - Coin Surrounding Chest on Spire Near Start #2" },
            { "2_03_00409", "Pizza Time - Chest on Spire Near Start" },
            { "2_03_00411", "Pizza Time - Coin Surrounding Chest on Spire Near Start #3" },
            { "2_03_00410", "Pizza Time - Coin Surrounding Chest on Spire Near Start #4" },
            { "2_03_00142", "Pizza Time - Coin Surrounding Safe on Spire Near Start #1" },
            { "2_03_00139", "Pizza Time - Coin Surrounding Safe on Spire Near Start #2" },
            { "2_03_00143", "Pizza Time - Coin Surrounding Safe on Spire Near Start #3" },
            { "2_03_00140", "Pizza Time - Safe on Spire Near Start" },
            { "2_03_00137", "Pizza Time - Coin Surrounding Safe on Spire Near Start #4" },
            { "2_03_00141", "Pizza Time - Coin Surrounding Safe on Spire Near Start #5" },
            { "2_03_00138", "Pizza Time - Coin Surrounding Safe on Spire Near Start #6" },
        };

        [Description("Pizza Time - Pizza King's Path Upper Area")]
        public static Dictionary<string, string> PizzaTimeUpperPizzaPath = new()
        {
            { string.Empty, nameof(PizzaTimeUpperPizzaPath) + " - !PLACEHOLDER!" },
        };

        [Description("Pizza Time - Pizza King's Quest")]
        public static Dictionary<string, string> PizzaTimePizzaKing = new()
        {
            { "2_01_00007", "Pizza Time - Gear - From Pizza King" },
        };

        [Description("Pizza Time Hat World")]
        public static Dictionary<string, string> PizzaTimeHatWorld = new()
        {
            { "2_07_00002", "Purchase Top Hat" },
            { "2_07_00001", "Purchase Propeller Cap" },
            { "2_07_00000", "Purchase No Hat" },
            { "2_07_00007", "Purchase Chef Hat" },
            { "2_07_00008", "Purchase Spaghetti Hat" },
        };

        [Description("400°")]
        public static Dictionary<string, string> FourHundredDegrees = new()
        {
            { "2_01_00009", "400° - Gear" },
        };

        [Description("600°")]
        public static Dictionary<string, string> SixHundredDegrees = new()
        {
            { "2_01_00010", "600° - Gear" },
        };

        [Description("900°")]
        public static Dictionary<string, string> NineHundredDegrees = new()
        {
            { "2_01_00011", "900° - Gear" },
        };

        [Description("Pizza Time Sewers")]
        public static Dictionary<string, string> PizzaTimeSewer = new()
        {
            { string.Empty, nameof(PizzaTimeSewer) + " - !PLACEHOLDER!" },
        };

        public static Dictionary<string, string> PizzaTimeSpecialRules = new()
        {
            { "400° - Gear", "B1/J1" },
            { "600° - Gear", "B1/J1" },
            { "900° - Gear", "B1 | X2+J1" },
        };

        #endregion

        #region Tosla's Offices

        [Description("Tosla Square - Starting Area")]
        public static Dictionary<string, string> ToslaSquareStartingArea = new()
        {
            { "5_09_00760", "Tosla Square - Checkpoint in Front of Tosla's Offices" },
            { "5_21_00004", "Tosla Square - Cheese Behind Billboard at Start" },
            { "5_21_00000", "Tosla Square - Cheese in Alley Left of Start" },
            { "5_21_00003", "Tosla Square - Cheese in Alley Right of Start" },
            { "5_01_00011", "Tosla Square - Gear - Oil Pump" },
            { "5_03_00062", "Tosla Square - Coin on Ramp in Alley #1" },
            { "5_03_00061", "Tosla Square - Coin on Ramp in Alley #2" },
            { "5_03_00064", "Tosla Square - Coin on Ramp in Alley #3" },
            { "5_03_00063", "Tosla Square - Coin on Ramp in Alley #4" },
            { "5_03_00066", "Tosla Square - Coin on Ramp in Alley #5" },
            { "5_03_00065", "Tosla Square - Coin on Ramp in Alley #6" },
            { "5_03_00068", "Tosla Square - Coin on Ramp in Alley #7" },
            { "5_03_00067", "Tosla Square - Coin on Ramp in Alley #8" },
        };

        [Description("Tosla Square - Tosla Sign")]
        public static Dictionary<string, string> ToslaSquareToslaSign = new()
        {
            { "5_03_00161", "Tosla Square - Coin on Tosla Sign #1" },
            { "5_03_00162", "Tosla Square - Coin on Tosla Sign #2" },
            { "5_03_00163", "Tosla Square - Coin Bag on Tosla Sign" },
            { "5_03_00164", "Tosla Square - Coin on Tosla Sign #3" },
            { "5_03_00165", "Tosla Square - Coin on Tosla Sign #4" },
        };

        // Main thing separating this is what's technically accessible with J1
        [Description("Tosla Square - Lower Buildings")]
        public static Dictionary<string, string> ToslaSquareLowerBuildings = new()
        {
            { "5_09_00695", "Tosla Square - Checkpoint on Lower Buildings" },
            { "5_21_00001", "Tosla Square - Cheese on Lower Buildings" },
            { "5_03_00209", "Tosla Square - Coin on Ramp Left of Checkpoint on Lower Buildings #1" },
            { "5_03_00210", "Tosla Square - Coin on Ramp Left of Checkpoint on Lower Buildings #2" },
            { "5_03_00218", "Tosla Square - Coin on Ramp Left of Checkpoint on Lower Buildings #3" },
            { "5_03_00222", "Tosla Square - Coin on Ramp Left of Checkpoint on Lower Buildings #4" },
            { "5_03_00223", "Tosla Square - Coin on Ramp Left of Checkpoint on Lower Buildings #5" },
            { "5_03_00224", "Tosla Square - Coin on Ramp Left of Checkpoint on Lower Buildings #6" },
            { "5_03_00245", "Tosla Square - Coin on Ramp Left of Checkpoint on Lower Buildings #7" },
            { "5_03_00247", "Tosla Square - Coin on Ramp Left of Checkpoint on Lower Buildings #8" },
            { "5_03_00249", "Tosla Square - Coin on Ramp Left of Checkpoint on Lower Buildings #9" },
            { "5_03_00254", "Tosla Square - Coin on Ramp Left of Checkpoint on Lower Buildings #10" },
            { "5_03_00255", "Tosla Square - Coin on Ramp Left of Checkpoint on Lower Buildings #11" },
            { "5_03_00256", "Tosla Square - Coin on Ramp Left of Checkpoint on Lower Buildings #12" },
            { "5_03_00262", "Tosla Square - Coin on Ramp Left of Checkpoint on Lower Buildings #13" },
            { "5_03_00263", "Tosla Square - Coin on Ramp Left of Checkpoint on Lower Buildings #14" },
            { "5_03_00264", "Tosla Square - Coin on Ramp Left of Checkpoint on Lower Buildings #15" },
            { "5_03_00220", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #1" },
            { "5_03_00219", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #2" },
            { "5_03_00225", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #3" },
            { "5_03_00250", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #4" },
            { "5_03_00257", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #5" },
            { "5_03_00267", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #6" },
            { "5_03_00265", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #7" },
            { "5_03_00266", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #8" },
            { "5_03_00268", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #9" },
            { "5_03_00269", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #10" },
            { "5_03_00270", "Tosla Square - Coin Bag on Path Right of Checkpoint on Lower Buildings" },
            { "5_03_00271", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #11" },
            { "5_03_00272", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #12" },
            { "5_03_00273", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #13" },
            { "5_03_00274", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #14" },
            { "5_03_00275", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #15" },
            { "5_03_00276", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #16" },
            { "5_03_00277", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #17" },
            { "5_03_00279", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #18" },
            { "5_03_00280", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #19" },
            { "5_03_00281", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #20" },
            { "5_03_00282", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #21" },
            { "5_03_00278", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #22" },
            { "5_03_00283", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #23" },
            { "5_03_00284", "Tosla Square - Coin on Path Right of Checkpoint on Lower Buildings #24" },
            { "5_01_00003", "Tosla Square - Gear - In Lower Building Alcove" },
            { "5_03_00231", "Tosla Square - Coin on Ramp Towards Gelatin Hat #1" },
            { "5_03_00232", "Tosla Square - Coin on Ramp Towards Gelatin Hat #2" },
            { "5_03_00233", "Tosla Square - Coin on Ramp Towards Gelatin Hat #3" },
            { "5_03_00251", "Tosla Square - Coin on Ramp Towards Gelatin Hat #4" },
            { "5_03_00252", "Tosla Square - Coin on Ramp Towards Gelatin Hat #5" },
            { "5_03_00253", "Tosla Square - Coin on Ramp Towards Gelatin Hat #6" },
            { "5_03_00259", "Tosla Square - Coin on Ramp Towards Gelatin Hat #7" },
            { "5_03_00260", "Tosla Square - Coin on Ramp Towards Gelatin Hat #8" },
            { "5_03_00261", "Tosla Square - Coin on Ramp Towards Gelatin Hat #9" },
            { "5_03_00310", "Tosla Square - Coin Surrounding Gelatin Hat #1" },
            { "5_03_00311", "Tosla Square - Coin Bag Surrounding Gelatin Hat #1" },
            { "5_03_00312", "Tosla Square - Coin Surrounding Gelatin Hat #2" },
            { "5_03_00308", "Tosla Square - Coin Surrounding Gelatin Hat #3" },
            { "5_03_00309", "Tosla Square - Coin Surrounding Gelatin Hat #4" },
            { "5_03_00306", "Tosla Square - Coin Bag Surrounding Gelatin Hat #2" },
            { "5_07_00013", "Purchase Gelatin Hat" },
            { "5_03_00307", "Tosla Square - Coin Bag Surrounding Gelatin Hat #3" },
            { "5_03_00304", "Tosla Square - Coin Surrounding Gelatin Hat #5" },
            { "5_03_00305", "Tosla Square - Coin Surrounding Gelatin Hat #6" },
            { "5_03_00301", "Tosla Square - Coin Surrounding Gelatin Hat #7" },
            { "5_03_00302", "Tosla Square - Coin Bag Surrounding Gelatin Hat #4" },
            { "5_03_00303", "Tosla Square - Coin Surrounding Gelatin Hat #8" },
            { "5_03_00198", "Tosla Square - Coin on Building Under Gelatin Hat #1" },
            { "5_03_00199", "Tosla Square - Coin on Building Under Gelatin Hat #2" },
            { "5_03_00200", "Tosla Square - Coin Bag on Building Under Gelatin Hat" },
            { "5_03_00201", "Tosla Square - Coin on Building Under Gelatin Hat #3" },
            { "5_03_00202", "Tosla Square - Coin on Building Under Gelatin Hat #4" },
            { "5_03_00287", "Tosla Square - Coin on Building Below Tosla Employee Hat #1" },
            { "5_03_00286", "Tosla Square - Coin on Building Below Tosla Employee Hat #2" },
            { "5_03_00285", "Tosla Square - Coin on Building Below Tosla Employee Hat #3" },
            { "5_03_00290", "Tosla Square - Coin on Building Below Tosla Employee Hat #4" },
            { "5_03_00289", "Tosla Square - Coin on Building Below Tosla Employee Hat #5" },
            { "5_03_00288", "Tosla Square - Coin on Building Below Tosla Employee Hat #6" },
            { "5_03_00293", "Tosla Square - Coin on Building Below Tosla Employee Hat #7" },
            { "5_03_00292", "Tosla Square - Coin Bag on Building Below Tosla Employee Hat" },
            { "5_03_00291", "Tosla Square - Coin on Building Below Tosla Employee Hat #8" },
            { "5_03_00296", "Tosla Square - Coin on Building Below Tosla Employee Hat #9" },
            { "5_03_00295", "Tosla Square - Coin on Building Below Tosla Employee Hat #10" },
            { "5_03_00294", "Tosla Square - Coin on Building Below Tosla Employee Hat #11" },
            { "5_03_00299", "Tosla Square - Coin on Building Below Tosla Employee Hat #12" },
            { "5_03_00298", "Tosla Square - Coin on Building Below Tosla Employee Hat #13" },
            { "5_03_00297", "Tosla Square - Coin on Building Below Tosla Employee Hat #14" },
            { "5_03_00211", "Tosla Square - Coin on Buildings Below Homing Beacon Gear Path #1" },
            { "5_03_00212", "Tosla Square - Coin on Buildings Below Homing Beacon Gear Path #2" },
            { "5_03_00213", "Tosla Square - Coin on Buildings Below Homing Beacon Gear Path #3" },
            { "5_03_00214", "Tosla Square - Coin on Buildings Below Homing Beacon Gear Path #4" },
            { "5_03_00215", "Tosla Square - Coin on Buildings Below Homing Beacon Gear Path #5" },
            { "5_03_00216", "Tosla Square - Coin on Buildings Below Homing Beacon Gear Path #6" },
            { "5_03_00217", "Tosla Square - Coin on Buildings Below Homing Beacon Gear Path #7" },
            { "5_03_00226", "Tosla Square - Coin on Building Bump Below Homing Beacon Gear Path #1" },
            { "5_03_00227", "Tosla Square - Coin on Building Bump Below Homing Beacon Gear Path #2" },
            { "5_03_00228", "Tosla Square - Coin on Building Bump Below Homing Beacon Gear Path #3" },
            { "5_03_00229", "Tosla Square - Coin on Building Bump Below Homing Beacon Gear Path #4" },
            { "5_03_00230", "Tosla Square - Coin on Building Bump Below Homing Beacon Gear Path #5" },
            { "5_03_00203", "Tosla Square - Coin on Building Below Homing Beacon Path Gear #1" },
            { "5_03_00204", "Tosla Square - Coin on Building Below Homing Beacon Path Gear #2" },
            { "5_03_00205", "Tosla Square - Coin Bag on Building Below Homing Beacon Path Gear" },
            { "5_03_00206", "Tosla Square - Coin on Building Below Homing Beacon Path Gear #3" },
            { "5_03_00207", "Tosla Square - Coin on Building Below Homing Beacon Path Gear #4" },
            { "5_03_00243", "Tosla Square - Coin in Large Arrow Formation on Building #1" },
            { "5_03_00242", "Tosla Square - Coin in Large Arrow Formation on Building #2" },
            { "5_03_00241", "Tosla Square - Coin in Large Arrow Formation on Building #3" },
            { "5_03_00240", "Tosla Square - Coin in Large Arrow Formation on Building #4" },
            { "5_03_00239", "Tosla Square - Coin in Large Arrow Formation on Building #5" },
            { "5_03_00238", "Tosla Square - Coin in Large Arrow Formation on Building #6" },
            { "5_03_00248", "Tosla Square - Coin in Large Arrow Formation on Building #7" },
            { "5_03_00246", "Tosla Square - Coin in Large Arrow Formation on Building #8" },
            { "5_03_00244", "Tosla Square - Coin in Large Arrow Formation on Building #9" },
            { "5_03_00237", "Tosla Square - Coin in Large Arrow Formation on Building #10" },
            { "5_03_00236", "Tosla Square - Coin in Large Arrow Formation on Building #11" },
            { "5_03_00235", "Tosla Square - Coin in Large Arrow Formation on Building #12" },
            { "5_03_00234", "Tosla Square - Coin in Large Arrow Formation on Building #13" },
        };

        // Main thing separating this is what's technically accessible with J2
        [Description("Tosla Square - Medium High Buildings")]
        public static Dictionary<string, string> ToslaSquareMediumHighBuildings = new()
        {
            { "5_09_00655", "Tosla Square - Checkpoint on Upper Buildings Before Homing Beacons" },
            { "5_03_00320", "Tosla Square - Coin Surrounding Tosla Employee Hat #1" },
            { "5_03_00322", "Tosla Square - Coin Bag Surrounding Tosla Employee Hat #1" },
            { "5_03_00324", "Tosla Square - Coin Surrounding Tosla Employee Hat #2" },
            { "5_03_00317", "Tosla Square - Coin Surrounding Tosla Employee Hat #3" },
            { "5_03_00326", "Tosla Square - Coin Surrounding Tosla Employee Hat #4" },
            { "5_03_00318", "Tosla Square - Coin Bag Surrounding Tosla Employee Hat #2" },
            { "5_07_00015", "Purchase Tosla Employee Hat" },
            { "5_03_00327", "Tosla Square - Coin Bag Surrounding Tosla Employee Hat #3" },
            { "5_03_00319", "Tosla Square - Coin Surrounding Tosla Employee Hat #5" },
            { "5_03_00328", "Tosla Square - Coin Surrounding Tosla Employee Hat #6" },
            { "5_03_00321", "Tosla Square - Coin Surrounding Tosla Employee Hat #7" },
            { "5_03_00323", "Tosla Square - Coin Bag Surrounding Tosla Employee Hat #4" },
            { "5_03_00325", "Tosla Square - Coin Surrounding Tosla Employee Hat #8" },
        };

        [Description("Tosla Square - High Ground")]
        public static Dictionary<string, string> ToslaSquareHighGround = new()
        {
            { "5_01_00000", "Tosla Square - Gear - Homing Beacon Path" },
            { "5_21_00002", "Tosla Square - Cheese on Higher Building After Highest Homing Beacons" },
            { "5_03_00372", "Tosla Square - Coin on Higher Building Ramp After Highest Homing Beacons #1" },
            { "5_03_00373", "Tosla Square - Coin on Higher Building Ramp After Highest Homing Beacons #2" },
            { "5_03_00374", "Tosla Square - Coin on Higher Building Ramp After Highest Homing Beacons #3" },
            { "5_03_00376", "Tosla Square - Coin on Higher Building Ramp After Highest Homing Beacons #4" },
            { "5_03_00377", "Tosla Square - Coin on Higher Building Ramp After Highest Homing Beacons #5" },
            { "5_03_00378", "Tosla Square - Coin on Higher Building Ramp After Highest Homing Beacons #6" },
            { "5_03_00379", "Tosla Square - Coin on Higher Building Ramp After Highest Homing Beacons #7" },
            { "5_03_00380", "Tosla Square - Coin on Higher Building Ramp After Highest Homing Beacons #8" },
            { "5_03_00381", "Tosla Square - Coin on Higher Building Ramp After Highest Homing Beacons #9" },
            { "5_03_00402", "Tosla Square - Coin on Highest Non-Tosla Building #1" },
            { "5_03_00403", "Tosla Square - Coin on Highest Non-Tosla Building #2" },
            { "5_03_00404", "Tosla Square - Coin on Highest Non-Tosla Building #3" },
            { "5_03_00405", "Tosla Square - Coin on Highest Non-Tosla Building #4" },
            { "5_03_00406", "Tosla Square - Coin on Highest Non-Tosla Building #5" },
            { "5_03_00397", "Tosla Square - Coin on Highest Non-Tosla Building #6" },
            { "5_03_00398", "Tosla Square - Coin on Highest Non-Tosla Building #7" },
            { "5_03_00399", "Tosla Square - Coin Bag on Highest Non-Tosla Building" },
            { "5_03_00400", "Tosla Square - Coin on Highest Non-Tosla Building #8" },
            { "5_03_00401", "Tosla Square - Coin on Highest Non-Tosla Building #9" },
            { "5_03_00392", "Tosla Square - Coin on Highest Non-Tosla Building #10" },
            { "5_03_00393", "Tosla Square - Coin on Highest Non-Tosla Building #11" },
            { "5_03_00394", "Tosla Square - Coin on Highest Non-Tosla Building #12" },
            { "5_03_00395", "Tosla Square - Coin on Highest Non-Tosla Building #13" },
            { "5_03_00396", "Tosla Square - Coin on Highest Non-Tosla Building #14" },
            { "5_09_00560", "Tosla Square - Checkpoint on Final Building Before Suspended Scaffoldings" },
            { "5_03_00364", "Tosla Square - Coin Leading to Gear in Higher Building Alcove #1" },
            { "5_03_00365", "Tosla Square - Coin Leading to Gear in Higher Building Alcove #2" },
            { "5_03_00366", "Tosla Square - Coin Leading to Gear in Higher Building Alcove #3" },
            { "5_03_00367", "Tosla Square - Coin Leading to Gear in Higher Building Alcove #4" },
            { "5_03_00368", "Tosla Square - Coin Leading to Gear in Higher Building Alcove #5" },
            { "5_03_00369", "Tosla Square - Coin Leading to Gear in Higher Building Alcove #6" },
            { "5_03_00370", "Tosla Square - Coin Leading to Gear in Higher Building Alcove #7" },
            { "5_01_00004", "Tosla Square - Gear - In Higher Building Alcove" },
            { "5_03_00363", "Tosla Square - Coin on Marble Pillar Connected to Building #1" },
            { "5_03_00362", "Tosla Square - Coin on Marble Pillar Connected to Building #2" },
            { "5_03_00361", "Tosla Square - Coin on Marble Pillar Connected to Building #3" },
            { "5_03_00360", "Tosla Square - Coin on Marble Pillar Connected to Building #4" },
            { "5_03_00359", "Tosla Square - Coin on Marble Pillar Connected to Building #5" },
            { "5_02_00000", "Tosla Square - Bunny - In Marble Pillar Alcove" },
            { "5_03_00358", "Tosla Square - Coin on Marble Pillar in Back-Right Corner #1" },
            { "5_03_00355", "Tosla Square - Coin on Marble Pillar in Back-Right Corner #2" },
            { "5_03_00356", "Tosla Square - Coin on Marble Pillar in Back-Right Corner #3" },
            { "5_03_00357", "Tosla Square - Coin on Marble Pillar in Back-Right Corner #4" },
            { "5_03_00352", "Tosla Square - Coin on Marble Pillar in Back-Right Corner #5" },
            { "5_03_00353", "Tosla Square - Coin Bag on Marble Pillar in Back-Right Corner" },
            { "5_03_00354", "Tosla Square - Coin on Marble Pillar in Back-Right Corner #6" },
            { "5_03_00349", "Tosla Square - Coin on Marble Pillar in Back-Right Corner #7" },
            { "5_03_00350", "Tosla Square - Coin on Marble Pillar in Back-Right Corner #8" },
            { "5_03_00351", "Tosla Square - Coin on Marble Pillar in Back-Right Corner #9" },
            { "5_03_00348", "Tosla Square - Coin on Marble Pillar in Back-Right Corner #10" },
            { "5_01_00002", "Tosla Square - Gear - Under Marble Arch" },
            { "5_03_00346", "Tosla Square - Coin on Marble Pillar Directly Behind Office Building #1" },
            { "5_03_00343", "Tosla Square - Coin on Marble Pillar Directly Behind Office Building #2" },
            { "5_03_00344", "Tosla Square - Coin on Marble Pillar Directly Behind Office Building #3" },
            { "5_03_00345", "Tosla Square - Coin on Marble Pillar Directly Behind Office Building #4" },
            { "5_03_00338", "Tosla Square - Coin on Marble Pillar Directly Behind Office Building #5" },
            { "5_03_00339", "Tosla Square - Coin on Marble Pillar Directly Behind Office Building #6" },
            { "5_03_00340", "Tosla Square - Coin Bag on Marble Pillar Directly Behind Office Building" },
            { "5_03_00341", "Tosla Square - Coin on Marble Pillar Directly Behind Office Building #7" },
            { "5_03_00342", "Tosla Square - Coin on Marble Pillar Directly Behind Office Building #8" },
            { "5_03_00335", "Tosla Square - Coin on Marble Pillar Directly Behind Office Building #9" },
            { "5_03_00336", "Tosla Square - Coin on Marble Pillar Directly Behind Office Building #10" },
            { "5_03_00337", "Tosla Square - Coin on Marble Pillar Directly Behind Office Building #11" },
            { "5_03_00334", "Tosla Square - Coin on Marble Pillar Directly Behind Office Building #12" },
            { "5_01_00005", "Tosla Square - Gear - In Giant Gear Logo" },
        };

        [Description("Tosla Square - Highest Ground")]
        public static Dictionary<string, string> ToslaSquareHighestGround = new()
        {
            { "5_09_01145", "Tosla Square - Checkpoint on Marble Pillar" },
            { "5_02_00001", "Tosla Square - Bunny - On High Building" },
            { "5_03_00383", "Tosla Square - Coin on Suspended Scaffolding #1" },
            { "5_03_00385", "Tosla Square - Coin on Suspended Scaffolding #2" },
            { "5_03_00387", "Tosla Square - Coin on Suspended Scaffolding #3" },
            { "5_03_00389", "Tosla Square - Coin on Suspended Scaffolding #4" },
            { "5_03_00390", "Tosla Square - Coin on Suspended Scaffolding #5" },
            { "5_03_00391", "Tosla Square - Coin on Suspended Scaffolding #6" },
            { "5_03_00407", "Tosla Square - Coin on Suspended Scaffolding #7" },
            { "5_03_00408", "Tosla Square - Coin on Suspended Scaffolding #8" },
            { "5_03_00409", "Tosla Square - Coin on Suspended Scaffolding #9" },
            { "5_03_00410", "Tosla Square - Coin on Suspended Scaffolding #10" },
            { "5_01_00001", "Tosla Square - Gear - On Suspended Scaffolding" },
        };

        [Description("Tosla Offices (Ground Floor)")]
        public static Dictionary<string, string> ToslaOfficesGroundFloor = new()
        {
            { "5_01_00006", "Tosla Offices (Ground Floor) - Gear - Above Exit" },
        };

        [Description("Tosla Offices (Second Floor)")]
        public static Dictionary<string, string> ToslaOfficesSecondFloor = new()
        {
            { "5_09_00115", "Tosla Offices (Second Floor) - Checkpoint" },
            { "5_03_00091", "Tosla Offices (Second Floor) - Coin Near Down Elevator #1" },
            { "5_03_00093", "Tosla Offices (Second Floor) - Coin Near Down Elevator #2" },
            { "5_03_00095", "Tosla Offices (Second Floor) - Coin Near Down Elevator #3" },
            { "5_03_00097", "Tosla Offices (Second Floor) - Coin Near Down Elevator #4" },
            { "5_03_00099", "Tosla Offices (Second Floor) - Coin Near Down Elevator #5" },
            { "5_03_00101", "Tosla Offices (Second Floor) - Coin Near Down Elevator #6" },
            { "5_03_00103", "Tosla Offices (Second Floor) - Coin Near Down Elevator #7" },
            { "5_03_00105", "Tosla Offices (Second Floor) - Coin Near Down Elevator #8" },
            { "5_03_00107", "Tosla Offices (Second Floor) - Coin Near Down Elevator #9" },
            { "5_03_00109", "Tosla Offices (Second Floor) - Coin Bag Near Down Elevator" },
            { "5_03_00090", "Tosla Offices (Second Floor) - Coin Bag Near Up Elevator" },
            { "5_03_00092", "Tosla Offices (Second Floor) - Coin Near Up Elevator #1" },
            { "5_03_00094", "Tosla Offices (Second Floor) - Coin Near Up Elevator #2" },
            { "5_03_00096", "Tosla Offices (Second Floor) - Coin Near Up Elevator #3" },
            { "5_03_00098", "Tosla Offices (Second Floor) - Coin Near Up Elevator #4" },
            { "5_03_00100", "Tosla Offices (Second Floor) - Coin Near Up Elevator #5" },
            { "5_03_00102", "Tosla Offices (Second Floor) - Coin Near Up Elevator #6" },
            { "5_03_00104", "Tosla Offices (Second Floor) - Coin Near Up Elevator #7" },
            { "5_03_00106", "Tosla Offices (Second Floor) - Coin Near Up Elevator #8" },
            { "5_03_00108", "Tosla Offices (Second Floor) - Coin Near Up Elevator #9" },
            { "5_03_00110", "Tosla Offices (Second Floor) - Coin Near Up Elevator #10" },
        };

        [Description("Tosla Offices (Third Floor) - Starting Area")]
        public static Dictionary<string, string> ToslaOfficesThirdFloorStartingArea = new()
        {
            { "5_09_00275", "Tosla Offices (Third Floor) - Checkpoint" },
        };

        [Description("Tosla Offices (Third Floor) - After Golden Spring")]
        public static Dictionary<string, string> ToslaOfficesThirdFloorPostSpring = new()
        {
            { "5_01_00007", "Tosla Offices (Third Floor) - Gear" },
        };

        [Description("Tosla Offices (Fourth Floor) - Starting Area")]
        public static Dictionary<string, string> ToslaOfficesFourthFloorStartingArea = new()
        {
            { "5_09_00445", "Tosla Offices (Fourth Floor) - Checkpoint" },
            { "5_03_00118", "Tosla Offices (Fourth Floor) - Coin Leading Onto Desks Near Entrance #1" },
            { "5_03_00117", "Tosla Offices (Fourth Floor) - Coin Leading Onto Desks Near Entrance #2" },
            { "5_03_00116", "Tosla Offices (Fourth Floor) - Coin Leading Onto Desks Near Entrance #3" },
            { "5_03_00127", "Tosla Offices (Fourth Floor) - Coin Leading Onto Desks Near Entrance #4" },
            { "5_03_00141", "Tosla Offices (Fourth Floor) - Coin Leading Onto Desks Near Entrance #5" },
            { "5_03_00142", "Tosla Offices (Fourth Floor) - Coin Leading Onto Desks Near Entrance #6" },
            { "5_03_00143", "Tosla Offices (Fourth Floor) - Coin Leading Onto Desks Near Entrance #7" },
        };

        [Description("Tosla Offices (Fourth Floor) - Ledge Near Start")]
        public static Dictionary<string, string> ToslaOfficesFourthFloorLedgeNearStart = new()
        {
            { "5_03_00186", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #1" },
            { "5_03_00185", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #2" },
            { "5_03_00184", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #3" },
            { "5_03_00183", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #4" },
            { "5_03_00182", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #5" },
            { "5_03_00181", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #6" },
            { "5_03_00180", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #7" },
            { "5_03_00179", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #8" },
            { "5_03_00178", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #9" },
            { "5_03_00177", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #10" },
            { "5_03_00176", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #11" },
            { "5_03_00175", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #12" },
            { "5_03_00174", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #13" },
            { "5_03_00173", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #14" },
            { "5_03_00171", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #15" },
            { "5_03_00169", "Tosla Offices (Fourth Floor) - Coin on Ledge Near Start #16" },
            { "5_01_00008", "Tosla Offices (Fourth Floor) - Gear - Ledge Near Start" }
        };

        [Description("Tosla Offices (Fourth Floor) - After Ledge")]
        public static Dictionary<string, string> ToslaOfficesFourthFloorAfterLedge = new()
        {
            { "5_03_00160", "Tosla Offices (Fourth Floor) - Coin on Spiky Ledge #1" },
            { "5_03_00159", "Tosla Offices (Fourth Floor) - Coin on Spiky Ledge #2" },
            { "5_03_00158", "Tosla Offices (Fourth Floor) - Coin on Spiky Ledge #3" },
            { "5_03_00157", "Tosla Offices (Fourth Floor) - Coin on Spiky Ledge #4" },
            { "5_03_00156", "Tosla Offices (Fourth Floor) - Coin on Spiky Ledge #5" },
            { "5_03_00155", "Tosla Offices (Fourth Floor) - Coin on Spiky Ledge #6" },
            { "5_03_00154", "Tosla Offices (Fourth Floor) - Coin on Spiky Ledge #7" },
            { "5_03_00153", "Tosla Offices (Fourth Floor) - Coin on Spiky Ledge #8" },
            { "5_03_00152", "Tosla Offices (Fourth Floor) - Coin on Spiky Ledge #9" },
            { "5_03_00151", "Tosla Offices (Fourth Floor) - Coin on Spiky Ledge #10" },
            { "5_03_00150", "Tosla Offices (Fourth Floor) - Coin on Spiky Ledge #11" },
            { "5_03_00149", "Tosla Offices (Fourth Floor) - Coin on Spiky Ledge #12" },
            { "5_03_00148", "Tosla Offices (Fourth Floor) - Coin on Spiky Ledge #13" },
            { "5_03_00147", "Tosla Offices (Fourth Floor) - Coin on Spiky Ledge #14" },
            { "5_03_00146", "Tosla Offices (Fourth Floor) - Coin on Spiky Ledge #15" },
            { "5_03_00145", "Tosla Offices (Fourth Floor) - Chest on Spiky Ledge" },
            { "5_03_00140", "Tosla Offices (Fourth Floor) - Safe" },
            { "5_03_00136", "Tosla Offices (Fourth Floor) - Coin After Spiky Ledge #1" },
            { "5_03_00134", "Tosla Offices (Fourth Floor) - Coin After Spiky Ledge #2" },
            { "5_03_00133", "Tosla Offices (Fourth Floor) - Coin After Spiky Ledge #3" },
            { "5_03_00132", "Tosla Offices (Fourth Floor) - Coin After Spiky Ledge #4" },
            { "5_03_00131", "Tosla Offices (Fourth Floor) - Coin After Spiky Ledge #5" },
            { "5_03_00130", "Tosla Offices (Fourth Floor) - Coin After Spiky Ledge #6" },
            { "5_03_00129", "Tosla Offices (Fourth Floor) - Coin After Spiky Ledge #7" },
            { "5_03_00128", "Tosla Offices (Fourth Floor) - Coin After Spiky Ledge #8" },
            { "5_03_00119", "Tosla Offices (Fourth Floor) - Coin Bag After Spiky Ledge" },
            { "5_03_00135", "Tosla Offices (Fourth Floor) - Coin Bag Behind Window #1" },
            { "5_03_00137", "Tosla Offices (Fourth Floor) - Chest Behind Window" },
            { "5_03_00138", "Tosla Offices (Fourth Floor) - Coin Bag Behind Window #2" },
        };


        [Description("Tosla Offices (Fourth Floor) - High Ground")]
        public static Dictionary<string, string> ToslaOfficesFourthFloorHighGround = new()
        {
            { "5_03_00189", "Tosla Offices (Fourth Floor) - Coin on High Ledge #1" },
            { "5_03_00190", "Tosla Offices (Fourth Floor) - Coin on High Ledge #2" },
            { "5_03_00191", "Tosla Offices (Fourth Floor) - Coin on High Ledge #3" },
            { "5_03_00192", "Tosla Offices (Fourth Floor) - Coin on High Ledge #4" },
            { "5_03_00193", "Tosla Offices (Fourth Floor) - Coin on High Ledge #5" },
            { "5_03_00194", "Tosla Offices (Fourth Floor) - Coin on High Ledge #6" },
            { "5_03_00195", "Tosla Offices (Fourth Floor) - Coin on High Ledge #7" },
            { "5_03_00196", "Tosla Offices (Fourth Floor) - Coin on High Ledge #8" },
            { "5_03_00197", "Tosla Offices (Fourth Floor) - Coin on High Ledge #9" },
            { "5_07_00014", "Purchase Mug Hat" }
        };

        [Description("Tosla Offices (Fourth Floor) - After Golden Spring")]
        public static Dictionary<string, string> ToslaOfficesFourthFloorAfterGoldenSpring = new()
        {
            { "5_03_00126", "Tosla Offices (Fourth Floor) - Coin in Spike Hallway #1" },
            { "5_03_00125", "Tosla Offices (Fourth Floor) - Coin in Spike Hallway #2" },
            { "5_03_00124", "Tosla Offices (Fourth Floor) - Coin in Spike Hallway #3" },
            { "5_03_00123", "Tosla Offices (Fourth Floor) - Coin in Spike Hallway #4" },
            { "5_03_00122", "Tosla Offices (Fourth Floor) - Coin in Spike Hallway #5" },
            { "5_03_00121", "Tosla Offices (Fourth Floor) - Coin in Spike Hallway #6" },
            { "5_03_00120", "Tosla Offices (Fourth Floor) - Coin in Spike Hallway #7" },
            { "5_03_00113", "Tosla Offices (Fourth Floor) - Coin Near Up Elevator #1" },
            { "5_03_00114", "Tosla Offices (Fourth Floor) - Coin Near Up Elevator #2" },
            { "5_03_00115", "Tosla Offices (Fourth Floor) - Coin Bag Near Up Elevator" },
            { "5_03_00168", "Tosla Offices (Fourth Floor) - Coin on High Filing Cabinets #1" },
            { "5_03_00170", "Tosla Offices (Fourth Floor) - Coin on High Filing Cabinets #2" },
            { "5_03_00172", "Tosla Offices (Fourth Floor) - Coin Bag on High Filing Cabinets" },
        };

        [Description("Tosla Offices (Fifth Floor) - Starting Area")]
        public static Dictionary<string, string> ToslaOfficesFifthFloorStartingArea = new()
        {
            { "5_09_01595", "Tosla Offices (Fifth Floor) - Checkpoint" },
            { "5_03_00060", "Tosla Offices (Fifth Floor) - Coin Leading to First Golden Spring #1" },
            { "5_03_00059", "Tosla Offices (Fifth Floor) - Coin Leading to First Golden Spring #2" },
            { "5_03_00058", "Tosla Offices (Fifth Floor) - Coin Leading to First Golden Spring #3" },
            { "5_03_00057", "Tosla Offices (Fifth Floor) - Coin Leading to First Golden Spring #4" },
            { "5_03_00056", "Tosla Offices (Fifth Floor) - Coin Leading to First Golden Spring #5" },
            { "5_03_00055", "Tosla Offices (Fifth Floor) - Coin Leading to First Golden Spring #6" },
            { "5_03_00054", "Tosla Offices (Fifth Floor) - Coin Leading to First Golden Spring #7" },
            { "5_03_00053", "Tosla Offices (Fifth Floor) - Coin Leading to First Golden Spring #8" },
            { "5_03_00052", "Tosla Offices (Fifth Floor) - Coin Leading to First Golden Spring #9" },
            { "5_01_00010", "Tosla Offices (Fifth Floor) - Gear - On Pillar" },
        };

        [Description("Tosla Offices (Fifth Floor) - Golden Spring Area")]
        public static Dictionary<string, string> ToslaOfficesFifthFloorGoldenSpringArea = new()
        {
            { "5_03_00045", "Tosla Offices (Fifth Floor) - Coin Bag Between Upper Desks #1" },
            { "5_03_00035", "Tosla Offices (Fifth Floor) - Coin Bag Between Upper Desks #2" },
            { "5_03_00044", "Tosla Offices (Fifth Floor) - Coin Bag Between Lower Desks #1" },
            { "5_03_00034", "Tosla Offices (Fifth Floor) - Coin Bag Between Lower Desks #2" },
            { "5_03_00026", "Tosla Offices (Fifth Floor) - Coin Leading to Golden Spring in Desk Maze #1" },
            { "5_03_00028", "Tosla Offices (Fifth Floor) - Coin Leading to Golden Spring in Desk Maze #2" },
            { "5_03_00030", "Tosla Offices (Fifth Floor) - Coin Leading to Golden Spring in Desk Maze #3" },
            { "5_03_00032", "Tosla Offices (Fifth Floor) - Coin Leading to Golden Spring in Desk Maze #4" },
            { "5_03_00036", "Tosla Offices (Fifth Floor) - Coin Leading to Golden Spring in Desk Maze #5" },
            { "5_03_00038", "Tosla Offices (Fifth Floor) - Coin Leading to Golden Spring in Desk Maze #6" },
            { "5_03_00040", "Tosla Offices (Fifth Floor) - Coin Leading to Golden Spring in Desk Maze #7" },
            { "5_03_00042", "Tosla Offices (Fifth Floor) - Coin Leading to Golden Spring in Desk Maze #8" },
            { "5_03_00046", "Tosla Offices (Fifth Floor) - Coin Leading to Golden Spring in Desk Maze #9" },
            { "5_03_00048", "Tosla Offices (Fifth Floor) - Coin Leading to Golden Spring in Desk Maze #10" },
            { "5_03_00025", "Tosla Offices (Fifth Floor) - Coin Leading to Gear in Desk Maze #1" },
            { "5_03_00027", "Tosla Offices (Fifth Floor) - Coin Leading to Gear in Desk Maze #2" },
            { "5_03_00029", "Tosla Offices (Fifth Floor) - Coin Leading to Gear in Desk Maze #3" },
            { "5_03_00031", "Tosla Offices (Fifth Floor) - Coin Leading to Gear in Desk Maze #4" },
            { "5_03_00033", "Tosla Offices (Fifth Floor) - Coin Leading to Gear in Desk Maze #5" },
            { "5_03_00037", "Tosla Offices (Fifth Floor) - Coin Leading to Gear in Desk Maze #6" },
            { "5_03_00039", "Tosla Offices (Fifth Floor) - Coin Leading to Gear in Desk Maze #7" },
            { "5_03_00041", "Tosla Offices (Fifth Floor) - Coin Leading to Gear in Desk Maze #8" },
            { "5_03_00043", "Tosla Offices (Fifth Floor) - Coin Leading to Gear in Desk Maze #9" },
            { "5_03_00047", "Tosla Offices (Fifth Floor) - Coin Leading to Gear in Desk Maze #10" },
            { "5_01_00009", "Tosla Offices (Fifth Floor) - Gear - In Desk Maze" },
            { "5_03_00018", "Tosla Offices (Fifth Floor) - Coin Leading to Upper Chest in Desk Maze #1" },
            { "5_03_00019", "Tosla Offices (Fifth Floor) - Coin Leading to Upper Chest in Desk Maze #2" },
            { "5_03_00020", "Tosla Offices (Fifth Floor) - Coin Leading to Upper Chest in Desk Maze #3" },
            { "5_03_00021", "Tosla Offices (Fifth Floor) - Coin Leading to Upper Chest in Desk Maze #4" },
            { "5_03_00022", "Tosla Offices (Fifth Floor) - Coin Leading to Upper Chest in Desk Maze #5" },
            { "5_03_00023", "Tosla Offices (Fifth Floor) - Coin Leading to Upper Chest in Desk Maze #6" },
            { "5_03_00024", "Tosla Offices (Fifth Floor) - Chest in Top Half of Desk Maze" },
            { "5_03_00017", "Tosla Offices (Fifth Floor) - Coin Leading to Lower Chest in Desk Maze #1" },
            { "5_03_00016", "Tosla Offices (Fifth Floor) - Coin Leading to Lower Chest in Desk Maze #2" },
            { "5_03_00015", "Tosla Offices (Fifth Floor) - Coin Leading to Lower Chest in Desk Maze #3" },
            { "5_03_00014", "Tosla Offices (Fifth Floor) - Coin Leading to Lower Chest in Desk Maze #4" },
            { "5_03_00013", "Tosla Offices (Fifth Floor) - Coin Leading to Lower Chest in Desk Maze #5" },
            { "5_03_00012", "Tosla Offices (Fifth Floor) - Coin Leading to Lower Chest in Desk Maze #6" },
            { "5_03_00011", "Tosla Offices (Fifth Floor) - Chest in Bottom Half of Desk Maze" },
        };

        [Description("Tosla Offices (Fifth Floor) - Exit Area")]
        public static Dictionary<string, string> ToslaOfficesFifthFloorExitArea = new()
        {
            { string.Empty, nameof(ToslaOfficesFifthFloorExitArea) + " - !PLACEHOLDER!" }
        };

        [Description("Tosla Offices (Final Floor) - Starting Area")]
        public static Dictionary<string, string> ToslaOfficesFinalFloorStartingArea = new()
        {
            { "5_09_01260", "Tosla Offices (Final Floor) - Checkpoint" },
        };

        [Description("Tosla Offices (Final Floor) - Boss Fight")]
        public static Dictionary<string, string> ToslaOfficesFinalFloorBossFight = new()
        {
            { string.Empty, nameof(ToslaOfficesFinalFloorBossFight) + " - !PLACEHOLDER!" }
        };

        [Description("Tosla Offices (Employees Only) - Starting Area")]
        public static Dictionary<string, string> ToslaOfficesEmployeesOnlyStartingArea = new()
        {
            { "5_03_00010", "Tosla Offices (Employees Only) - Coin Near Entrance #1" },
            { "5_03_00009", "Tosla Offices (Employees Only) - Coin Near Entrance #2" },
            { "5_03_00008", "Tosla Offices (Employees Only) - Coin Near Entrance #3" },
            { "5_03_00007", "Tosla Offices (Employees Only) - Coin Near Entrance #4" },
            { "5_03_00006", "Tosla Offices (Employees Only) - Coin Near Entrance #5" },
            { "5_03_00005", "Tosla Offices (Employees Only) - Coin Near Entrance #6" },
            { "5_03_00004", "Tosla Offices (Employees Only) - Coin Near Entrance #7" },
            { "5_03_00003", "Tosla Offices (Employees Only) - Coin Near Entrance #8" },
            { "5_03_00002", "Tosla Offices (Employees Only) - Coin Near Entrance #9" },
            { "5_03_00001", "Tosla Offices (Employees Only) - Coin Near Entrance #10" },
            { "5_03_00074", "Tosla Offices (Employees Only) - Coin on Right Path Before Spikes #1" },
            { "5_03_00075", "Tosla Offices (Employees Only) - Coin on Right Path Before Spikes #2" },
            { "5_03_00076", "Tosla Offices (Employees Only) - Coin on Right Path Above Spikes #1" },
            { "5_03_00077", "Tosla Offices (Employees Only) - Coin on Right Path Above Spikes #2" },
            { "5_03_00078", "Tosla Offices (Employees Only) - Coin on Left Path #1" },
            { "5_03_00079", "Tosla Offices (Employees Only) - Coin on Left Path #2" },
            { "5_03_00080", "Tosla Offices (Employees Only) - Coin on Left Path #3" },
            { "5_03_00081", "Tosla Offices (Employees Only) - Coin on Left Path #4" },
            { "5_03_00082", "Tosla Offices (Employees Only) - Coin on Left Path #5" },
            { "5_03_00083", "Tosla Offices (Employees Only) - Coin on Left Path #6" },
            { "5_03_00084", "Tosla Offices (Employees Only) - Coin on Left Path #7" },
            { "5_03_00085", "Tosla Offices (Employees Only) - Coin on Left Path #8" },
            { "5_03_00086", "Tosla Offices (Employees Only) - Coin on Left Path #9" },
            { "5_03_00087", "Tosla Offices (Employees Only) - Coin on Left Path #10" },
            { "5_03_00088", "Tosla Offices (Employees Only) - Chest on Left Path" },
        };

        [Description("Tosla Offices (Employees Only) - Higher Ground")]
        public static Dictionary<string, string> ToslaOfficesEmployeesOnlyHigherGround = new()
        {
            { "5_02_00002", "Tosla Offices (Employees Only) - Bunny" },
            { "5_03_00069", "Tosla Offices (Employees Only) - Coin on Right Path After Spikes #1" },
            { "5_03_00070", "Tosla Offices (Employees Only) - Coin on Right Path After Spikes #2" },
            { "5_03_00071", "Tosla Offices (Employees Only) - Coin on Right Path After Spikes #3" },
            { "5_03_00072", "Tosla Offices (Employees Only) - Coin on Right Path After Spikes #4" },
            { "5_03_00073", "Tosla Offices (Employees Only) - Coin on Right Path After Spikes #5" },
        };

        public static Dictionary<string, string> ToslaOfficesSpecialRules = new()
        {
            { "Tosla Square - Gear - Oil Pump", "SP" },
            { "Tosla Offices (Ground Floor) - Gear - Above Exit", "X1/OS & J1 | J2" },
            { "Tosla Offices (Employees Only) - Bunny", "PMB" },
            { "Tosla Offices (Fifth Floor) - Gear - On Pillar", "PMB/PMJ" },
            { "Tosla Offices (Employees Only) - Coin on Right Path Above Spikes #1", "X1/PMJ/PMB" },
            { "Tosla Offices (Employees Only) - Coin on Right Path Above Spikes #2", "X3/PMJ/PMB" },
            { "Tosla Square - Bunny - On High Building", "B2 | X1+B1+J1" },
        };

        #endregion

        #region Gym Gears

        [Description("Gym Gears - Starting Area")]
        public static Dictionary<string, string> GymGearsStartingArea = new()
        {
            { "6_03_00000", "Gym Gears - Coin in Entrance Hallway #1" },
            { "6_03_00001", "Gym Gears - Coin in Entrance Hallway #2" },
            { "6_03_00002", "Gym Gears - Coin in Entrance Hallway #3" },
            { "6_03_00003", "Gym Gears - Coin in Entrance Hallway #4" },
            { "6_03_00004", "Gym Gears - Coin in Entrance Hallway #5" },
            { "6_03_00006", "Gym Gears - Coin in Entrance Hallway #6" },
            { "6_03_00012", "Gym Gears - Coin Between Entrance Pillars #1" },
            { "6_03_00016", "Gym Gears - Coin Bag Between Entrance Pillars" },
            { "6_03_00017", "Gym Gears - Coin Between Entrance Pillars #2" },
            { "6_03_00015", "Gym Gears - Coin in Entrance Weightlifting Area #1" },
            { "6_03_00011", "Gym Gears - Coin in Entrance Weightlifting Area #2" },
            { "6_03_00014", "Gym Gears - Coin in Entrance Weightlifting Area #3" },
            { "6_03_00010", "Gym Gears - Coin in Entrance Weightlifting Area #4" },
            { "6_03_00013", "Gym Gears - Coin in Entrance Weightlifting Area #5" },
            { "6_03_00009", "Gym Gears - Coin in Entrance Weightlifting Area #6" },
            { "6_03_00008", "Gym Gears - Coin in Entrance Weightlifting Area #7" },
            { "6_03_00007", "Gym Gears - Coin in Entrance Weightlifting Area #8" },
            { "6_21_00002", "Gym Gears - Cheese in Entrance Weightlifting Area" },
            { "6_03_00019", "Gym Gears - Coin Between Entrance Weightlifting Area Exit Hallway Pillars #1" },
            { "6_03_00020", "Gym Gears - Coin Between Entrance Weightlifting Area Exit Hallway Pillars #2" },
            { "6_03_00021", "Gym Gears - Coin Between Entrance Weightlifting Area Exit Hallway Pillars #3" },
            { "6_03_00022", "Gym Gears - Coin Between Entrance Weightlifting Area Exit Hallway Pillars #4" },
            { "6_03_00024", "Gym Gears - Coin Between Entrance Weightlifting Area Exit Hallway Pillars #5" },
            { "6_03_00027", "Gym Gears - Coin in Hallway to Main Area #1" },
            { "6_03_00029", "Gym Gears - Coin in Hallway to Main Area #2" },
            { "6_03_00030", "Gym Gears - Coin in Hallway to Main Area #3" },
            { "6_03_00048", "Gym Gears - Coin in Hallway to Main Area #4" },
            { "6_03_00049", "Gym Gears - Coin in Hallway to Main Area #5" },
            { "6_03_00050", "Gym Gears - Coin in Hallway to Main Area #6" },
            { "6_03_00051", "Gym Gears - Coin in Hallway to Main Area #7" },
            { "6_09_00170", "Gym Gears - Checkpoint in Hallway to Main Area" },
            { "6_03_00052", "Gym Gears - Coin in Hallway to Main Area #8" },
            { "6_03_00053", "Gym Gears - Coin in Hallway to Main Area #9" },
            { "6_03_00054", "Gym Gears - Coin in Hallway to Main Area #10" },
            { "6_03_00031", "Gym Gears - Coin in Left Row in Main Area #1" },
            { "6_03_00032", "Gym Gears - Coin in Left Row in Main Area #2" },
            { "6_03_00033", "Gym Gears - Coin in Left Row in Main Area #3" },
            { "6_03_00034", "Gym Gears - Coin in Left Row in Main Area #4" },
            { "6_03_00035", "Gym Gears - Coin in Left Row in Main Area #5" },
            { "6_03_00036", "Gym Gears - Coin in Left Row in Main Area #6" },
            { "6_03_00037", "Gym Gears - Coin in Left Row in Main Area #7" },
            { "6_03_00038", "Gym Gears - Coin in Left Row in Main Area #8" },
            { "6_03_00039", "Gym Gears - Coin in Left Row in Main Area #9" },
            { "6_03_00040", "Gym Gears - Coin in Left Row in Main Area #10" },
            { "6_03_00041", "Gym Gears - Coin in Left Row in Main Area #11" },
            { "6_03_00042", "Gym Gears - Coin in Left Row in Main Area #12" },
            { "6_03_00043", "Gym Gears - Coin in Left Row in Main Area #13" },
            { "6_03_00044", "Gym Gears - Coin in Left Row in Main Area #14" },
            { "6_03_00045", "Gym Gears - Coin in Left Row in Main Area #15" },
            { "6_03_00046", "Gym Gears - Coin in Left Row in Main Area #16" },
            { "6_03_00047", "Gym Gears - Coin in Left Row in Main Area #17" },
            { "6_03_00058", "Gym Gears - Coin in Right Row in Main Area #1" },
            { "6_03_00059", "Gym Gears - Coin in Right Row in Main Area #2" },
            { "6_03_00060", "Gym Gears - Coin in Right Row in Main Area #3" },
            { "6_03_00061", "Gym Gears - Coin in Right Row in Main Area #4" },
            { "6_03_00062", "Gym Gears - Coin in Right Row in Main Area #5" },
            { "6_03_00063", "Gym Gears - Coin in Right Row in Main Area #6" },
            { "6_03_00064", "Gym Gears - Coin in Right Row in Main Area #7" },
            { "6_03_00065", "Gym Gears - Coin in Right Row in Main Area #8" },
            { "6_03_00066", "Gym Gears - Coin in Right Row in Main Area #9" },
            { "6_03_00067", "Gym Gears - Coin in Right Row in Main Area #10" },
            { "6_03_00068", "Gym Gears - Coin in Right Row in Main Area #11" },
            { "6_03_00069", "Gym Gears - Coin in Right Row in Main Area #12" },
            { "6_03_00070", "Gym Gears - Coin in Right Row in Main Area #13" },
            { "6_03_00071", "Gym Gears - Coin in Right Row in Main Area #14" },
            { "6_03_00072", "Gym Gears - Coin in Right Row in Main Area #15" },
            { "6_03_00073", "Gym Gears - Coin in Right Row in Main Area #16" },
            { "6_03_00074", "Gym Gears - Coin in Right Row in Main Area #17" },
            { "6_03_00055", "Gym Gears - Chest in Center of Main Area" },
            { "6_03_00082", "Gym Gears - Coin Near Rock Climbing Wall #1" },
            { "6_03_00086", "Gym Gears - Coin Near Rock Climbing Wall #2" },
            { "6_03_00090", "Gym Gears - Coin Near Rock Climbing Wall #3" },
            { "6_03_00083", "Gym Gears - Coin Near Rock Climbing Wall #4" },
            { "6_03_00087", "Gym Gears - Coin Near Rock Climbing Wall #5" },
            { "6_03_00091", "Gym Gears - Coin Near Rock Climbing Wall #6" },
            { "6_03_00084", "Gym Gears - Coin Near Rock Climbing Wall #7" },
            { "6_03_00088", "Gym Gears - Coin Near Rock Climbing Wall #8" },
            { "6_03_00092", "Gym Gears - Coin Near Rock Climbing Wall #9" },
            { "6_03_00057", "Gym Gears - Coin Near Back Window #1" },
            { "6_03_00076", "Gym Gears - Coin Near Back Window #2" },
            { "6_03_00078", "Gym Gears - Coin Near Back Window #3" },
            { "6_03_00080", "Gym Gears - Coin Near Back Window #4" },
            { "6_03_00085", "Gym Gears - Coin Near Back Window #5" },
            { "6_03_00081", "Gym Gears - Coin Near Front Window #1" },
            { "6_03_00079", "Gym Gears - Coin Near Front Window #2" },
            { "6_03_00077", "Gym Gears - Coin Near Front Window #3" },
            { "6_03_00075", "Gym Gears - Coin Near Front Window #4" },
            { "6_03_00056", "Gym Gears - Coin Near Front Window #5" },
            { "6_03_00023", "Gym Gears - Coin in Main Area Poster Corner #1" },
            { "6_03_00025", "Gym Gears - Coin in Main Area Poster Corner #2" },
            { "6_03_00028", "Gym Gears - Coin in Main Area Poster Corner #3" },
            { "6_21_00001", "Gym Gears - Cheese Under Spin Blocks #1" },
            { "6_21_00000", "Gym Gears - Cheese Under Spin Blocks #2" },
            { "6_03_00089", "Gym Gears - Coin in Ultra Chad Hallway #1" },
            { "6_03_00093", "Gym Gears - Coin in Ultra Chad Hallway #2" },
            { "6_03_00094", "Gym Gears - Coin in Ultra Chad Hallway #3" },
            { "6_03_00095", "Gym Gears - Coin in Ultra Chad Hallway #4" },
            { "6_03_00096", "Gym Gears - Coin in Ultra Chad Hallway #5" },
            { "6_03_00097", "Gym Gears - Coin in Ultra Chad Hallway #6" },
            { "6_03_00098", "Gym Gears - Coin in Ultra Chad Hallway #7" },
        };

        [Description("Gym Gears - Jump or Expert 1")]
        public static Dictionary<string, string> GymGearsExpert1 = new()
        {
            { "6_03_00099", "Gym Gears - Coin on Steps in Entrance Weightlifting Area #1" },
            { "6_03_00100", "Gym Gears - Coin on Left Side Steps in Main Area #1" },
        };

        [Description("Gym Gears - Jump or Expert 2")]
        public static Dictionary<string, string> GymGearsExpert2 = new()
        {
            { "6_03_00101", "Gym Gears - Coin on Steps in Entrance Weightlifting Area #2" },
            { "6_03_00108", "Gym Gears - Coin on 20 Tons Block Steps in Entrance Weightlifting Area #1" },
            { "6_03_00114", "Gym Gears - Coin on 20 Tons Block Steps in Entrance Weightlifting Area #2" },
            { "6_03_00121", "Gym Gears - Coin on 20 Tons Block Steps in Entrance Weightlifting Area #3" },
            { "6_03_00126", "Gym Gears - Coin Bag on 20 Tons Block in Entrance Weightlifting Area" },
            { "6_03_00122", "Gym Gears - Coin on 20 Tons Block Steps in Entrance Weightlifting Area #4" },
            { "6_03_00127", "Gym Gears - Coin on 20 Tons Block Steps in Entrance Weightlifting Area #5" },
            { "6_03_00133", "Gym Gears - Coin on 20 Tons Block Steps in Entrance Weightlifting Area #6" },
            { "6_03_00138", "Gym Gears - Chest on 20 Tons Block in Entrance Weightlifting Area" },
            { "6_03_00102", "Gym Gears - Coin on Left Side Steps in Main Area #2" },
            { "6_03_00105", "Gym Gears - Coin on Left Side Steps 20 Tons Block in Main Area #1" },
            { "6_03_00111", "Gym Gears - Coin on Left Side Steps 20 Tons Block in Main Area #2" },
            { "6_03_00118", "Gym Gears - Coin on Left Side Steps 20 Tons Block in Main Area #3" },
            { "6_03_00109", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #1" },
            { "6_03_00115", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #2" },
            { "6_03_00123", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #3" },
            { "6_03_00124", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #4" },
            { "6_03_00128", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #5" },
            { "6_03_00136", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #6" },
            { "6_03_00137", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #7" },
            { "6_03_00150", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #8" },
            { "6_03_00154", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #9" },
            { "6_03_00157", "Gym Gears - Coin Bag on 20 Tons Block Stairway to Upper Area #1" },
            { "6_03_00155", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #10" },
            { "6_03_00158", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #11" },
            { "6_03_00162", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #12" },
            { "6_03_00156", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #13" },
            { "6_03_00159", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #14" },
            { "6_03_00163", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #15" },
            { "6_09_00350", "Gym Gears - Checkpoint Halfway to Upper Area" },
            { "6_03_00160", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #16" },
            { "6_03_00164", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #17" },
            { "6_03_00168", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #18" },
            { "6_03_00173", "Gym Gears - Coin Bag on 20 Tons Block Stairway to Upper Area #2" },
            { "6_03_00165", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #19" },
            { "6_03_00169", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #20" },
            { "6_03_00174", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #21" },
            { "6_03_00178", "Gym Gears - Chest on 20 Tons Block Stairway to Upper Area" },
            { "6_03_00170", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #22" },
            { "6_03_00175", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #23" },
            { "6_03_00179", "Gym Gears - Coin on 20 Tons Block Stairway to Upper Area #24" },
            { "6_01_00003", "Gym Gears - Gear - Top of 20 Tons Block Stairway to Upper Area" },
            { "6_02_00001", "Gym Gears - Bunny - Back of Main Area" },
        };

        [Description("Gym Gears - Jump or Expert 2 Boost")]
        public static Dictionary<string, string> GymGearsExpert2Boost = new()
        {
            { "6_03_00104", "Gym Gears - Coin on 20 Tons Block Near Hat in Entrance Weightlifting Area #1" },
            { "6_03_00110", "Gym Gears - Coin on 20 Tons Block Near Hat in Entrance Weightlifting Area #2" },
            { "6_03_00117", "Gym Gears - Coin on 20 Tons Block Near Hat in Entrance Weightlifting Area #3" },
            { "6_03_00103", "Gym Gears - Coin Bag on Broken Pillar in Ultra Chad Room" },
            { "6_03_00107", "Gym Gears - Coin on Left Back 20 Tons Block in Main Area #1" },
            { "6_03_00113", "Gym Gears - Coin on Left Back 20 Tons Block in Main Area #2" },
            { "6_03_00120", "Gym Gears - Coin on Left Back 20 Tons Block in Main Area #3" },
            { "6_03_00106", "Gym Gears - Coin on Left Center 20 Tons Block in Main Area #1" },
            { "6_03_00112", "Gym Gears - Coin on Left Center 20 Tons Block in Main Area #2" },
            { "6_03_00119", "Gym Gears - Coin on Left Center 20 Tons Block in Main Area #3" },
            { "6_01_00001", "Gym Gears - Gear - Back Left Corner of Main Area" },
            { "6_03_00134", "Gym Gears - Coin on 20 Tons Block Towards Bunny #1" },
            { "6_03_00139", "Gym Gears - Coin on 20 Tons Block Towards Bunny #2" },
            { "6_03_00152", "Gym Gears - Coin on 20 Tons Block Towards Bunny #3" },
            { "6_03_00135", "Gym Gears - Coin on 20 Tons Block Towards Bunny #4" },
            { "6_03_00140", "Gym Gears - Coin on 20 Tons Block Towards Bunny #5" },
            { "6_03_00153", "Gym Gears - Coin on 20 Tons Block Towards Bunny #6" },
            { "6_09_00360", "Gym Gears - Checkpoint Near Bunny" },
        };

        [Description("Gym Gears - Jump or Expert 3 Boost")]
        public static Dictionary<string, string> GymGearsExpert3Boost = new()
        {
            { "6_07_00017", "Purchase Syringe Hat" },
            { "6_03_00130", "Gym Gears - Coin on Beam Above Entrance Weightlifting Area #1" },
            { "6_01_00000", "Gym Gears - Gear - Beam Above Entrance Weightlifting Area" },
            { "6_03_00132", "Gym Gears - Coin on Beam Above Entrance Weightlifting Area #2" },
            { "6_03_00185", "Gym Gears - Coin on Upper Area Stairway #1" },
            { "6_03_00190", "Gym Gears - Coin on Upper Area Stairway #2" },
            { "6_03_00194", "Gym Gears - Coin on Upper Area Stairway #3" },
            { "6_03_00195", "Gym Gears - Coin on Upper Area 20 Tons Block #1" },
            { "6_03_00196", "Gym Gears - Coin on Upper Area 20 Tons Block #2" },
            { "6_03_00197", "Gym Gears - Coin on Upper Area 20 Tons Block #3" },
            { "6_03_00198", "Gym Gears - Coin on Upper Area 20 Tons Block #4" },
            { "6_03_00231", "Gym Gears - Coin on Upper Area 20 Tons Block #5" },
            { "6_01_00005", "Gym Gears - Gear - Highest Point" },
            { "6_03_00217", "Gym Gears - Coin on Beam Above Main Area #1" },
            { "6_03_00216", "Gym Gears - Coin on Beam Above Main Area #2" },
            { "6_03_00215", "Gym Gears - Coin on Beam Above Main Area #3" },
            { "6_03_00214", "Gym Gears - Coin on Beam Above Main Area #4" },
            { "6_03_00213", "Gym Gears - Coin on Beam Above Main Area #5" },
            { "6_03_00212", "Gym Gears - Coin on Beam Above Main Area #6" },
            { "6_03_00211", "Gym Gears - Coin on Beam Above Main Area #7" },
            { "6_03_00210", "Gym Gears - Coin on Beam Above Main Area #8" },
            { "6_03_00209", "Gym Gears - Coin on Beam Above Main Area #9" },
            { "6_03_00208", "Gym Gears - Chest on Beam Above Main Area" },
            { "6_03_00207", "Gym Gears - Coin on Beam Above Main Area #10" },
            { "6_03_00206", "Gym Gears - Coin on Beam Above Main Area #11" },
            { "6_03_00205", "Gym Gears - Coin on Beam Above Main Area #12" },
            { "6_03_00204", "Gym Gears - Coin on Beam Above Main Area #13" },
            { "6_03_00203", "Gym Gears - Coin on Beam Above Main Area #14" },
            { "6_03_00202", "Gym Gears - Coin on Beam Above Main Area #15" },
            { "6_03_00201", "Gym Gears - Coin on Beam Above Main Area #16" },
            { "6_03_00200", "Gym Gears - Coin on Beam Above Main Area #17" },
            { "6_03_00199", "Gym Gears - Coin on Beam Above Main Area #18" },
            { "6_03_00218", "Gym Gears - Coin on Beam Above Main Area #19" },
            { "6_03_00219", "Gym Gears - Coin on Beam Above Main Area #20" },
            { "6_03_00220", "Gym Gears - Coin on Beam Above Main Area #21" },
            { "6_03_00221", "Gym Gears - Coin on Beam Above Main Area #22" },
            { "6_03_00222", "Gym Gears - Coin on Beam Above Main Area #23" },
            { "6_03_00223", "Gym Gears - Coin on Beam Above Main Area #24" },
            { "6_03_00224", "Gym Gears - Coin Bag on Beam Above Main Area #1" },
            { "6_03_00225", "Gym Gears - Coin Bag on Beam Above Main Area #2" },
            { "6_03_00227", "Gym Gears - Coin on Beam Above Main Area #25" },
            { "6_03_00228", "Gym Gears - Coin on Beam Above Main Area #26" },
            { "6_03_00229", "Gym Gears - Coin on Beam Above Main Area #27" },
            { "6_03_00230", "Gym Gears - Coin on Beam Above Main Area #28" },
            { "6_03_00232", "Gym Gears - Coin on Beam Above Main Area #29" },
            { "6_03_00233", "Gym Gears - Coin on Beam Above Main Area #30" },
            { "6_02_00000", "Gym Gears - Bunny - On Center Pillar" },
            { "6_03_00149", "Gym Gears - Coin in Alcove Above Entrance to Main Area #1" },
            { "6_03_00146", "Gym Gears - Coin in Alcove Above Entrance to Main Area #2" },
            { "6_03_00143", "Gym Gears - Coin in Alcove Above Entrance to Main Area #3" },
            { "6_03_00148", "Gym Gears - Coin in Alcove Above Entrance to Main Area #4" },
            { "6_03_00145", "Gym Gears - Coin in Alcove Above Entrance to Main Area #5" },
            { "6_03_00142", "Gym Gears - Coin in Alcove Above Entrance to Main Area #6" },
            { "6_03_00147", "Gym Gears - Coin in Alcove Above Entrance to Main Area #7" },
            { "6_03_00144", "Gym Gears - Coin in Alcove Above Entrance to Main Area #8" },
            { "6_03_00141", "Gym Gears - Coin in Alcove Above Entrance to Main Area #9" },
            { "6_03_00161", "Gym Gears - Coin on 20 Tons Block in Alcove Above Entrance to Main Area #1" },
            { "6_03_00166", "Gym Gears - Coin on 20 Tons Block in Alcove Above Entrance to Main Area #2" },
            { "6_03_00172", "Gym Gears - Coin on 20 Tons Block in Alcove Above Entrance to Main Area #3" },
            { "6_03_00177", "Gym Gears - Coin Bag on 20 Tons Block in Alcove Above Entrance to Main Area #1" },
            { "6_03_00171", "Gym Gears - Coin on 20 Tons Block in Alcove Above Entrance to Main Area #4" },
            { "6_03_00176", "Gym Gears - Coin on 20 Tons Block in Alcove Above Entrance to Main Area #5" },
            { "6_03_00180", "Gym Gears - Coin on 20 Tons Block in Alcove Above Entrance to Main Area #6" },
            { "6_03_00183", "Gym Gears - Coin Bag on 20 Tons Block in Alcove Above Entrance to Main Area #2" },
            { "6_03_00181", "Gym Gears - Coin on 20 Tons Block in Alcove Above Entrance to Main Area #7" },
            { "6_03_00184", "Gym Gears - Coin on 20 Tons Block in Alcove Above Entrance to Main Area #8" },
            { "6_03_00187", "Gym Gears - Coin on 20 Tons Block in Alcove Above Entrance to Main Area #9" },
            { "6_03_00189", "Gym Gears - Chest on 20 Tons Block in Alcove Above Entrance to Main Area" },
            { "6_03_00186", "Gym Gears - Coin on 20 Tons Block in Alcove Above Entrance to Main Area #10" },
            { "6_03_00188", "Gym Gears - Coin on 20 Tons Block in Alcove Above Entrance to Main Area #11" },
            { "6_03_00191", "Gym Gears - Coin on 20 Tons Block in Alcove Above Entrance to Main Area #12" },
            { "6_01_00002", "Gym Gears - Gear - Alcove Above Entrance to Main Area" },
            { "6_03_00116", "Gym Gears - Coin Bag on Pillar in Ultra Chad Room" },
            { "6_01_00004", "Gym Gears - Gear - Ultra Chad Room" },
            { "6_02_00002", "Gym Gears - Bunny - Ultra Chad Room" },
            { "6_07_00016", "Purchase Flexing Hat" },
        };

        [Description("Gym Gears - Hidden Coins")]
        public static Dictionary<string, string> GymGearsHiddenCoins = new()
        {
            { "6_03_00005", "Gym Gears - Coin Inside Entrance Pillar" },
            { "6_03_00018", "Gym Gears - Coin Inside Entrance Weightlifting Area Exit Hallway Pillar #1" },
            { "6_03_00026", "Gym Gears - Coin Inside Entrance Weightlifting Area Exit Hallway Pillar #2" },
        };

        public static Dictionary<string, string> GymGearsSpecialRules = new()
        {
            { "Gym Gears - Bunny - Ultra Chad Room", "X1+J1 | X3/J2" },
            { "Gym Gears - Bunny - Back of Main Area", "X3/J1/B1" },
        };

        #endregion

        #region Fecal Matters

        [Description("Fecal Matters - Starting Area")]
        public static Dictionary<string, string> FecalMattersStartingArea = new()
        {
            { "7_03_00003", "Fecal Matters - Coin in Row Between Roundabout and Entrance #1" },
            { "7_03_00004", "Fecal Matters - Coin in Row Between Roundabout and Entrance #2" },
            { "7_03_00005", "Fecal Matters - Coin in Row Between Roundabout and Entrance #3" },
            { "7_03_00006", "Fecal Matters - Coin in Row Between Roundabout and Entrance #4" },
            { "7_03_00007", "Fecal Matters - Coin in Row Between Roundabout and Entrance #5" },
            { "7_03_00008", "Fecal Matters - Coin in Row Between Roundabout and Entrance #6" },
            { "7_03_00009", "Fecal Matters - Coin in Row Between Roundabout and Entrance #7" },
            { "7_03_00016", "Fecal Matters - Coin in Row from Roundabout Towards Village Island #1" },
            { "7_03_00015", "Fecal Matters - Coin in Row from Roundabout Towards Village Island #2" },
            { "7_03_00014", "Fecal Matters - Coin in Row from Roundabout Towards Village Island #3" },
            { "7_03_00013", "Fecal Matters - Coin in Row from Roundabout Towards Village Island #4" },
            { "7_03_00012", "Fecal Matters - Coin in Row from Roundabout Towards Village Island #5" },
            { "7_03_00022", "Fecal Matters - Coin in Row from Roundabout Towards Mountain #1" },
            { "7_03_00024", "Fecal Matters - Coin in Row from Roundabout Towards Mountain #2" },
            { "7_03_00026", "Fecal Matters - Coin in Row from Roundabout Towards Mountain #3" },
            { "7_03_00028", "Fecal Matters - Coin in Row from Roundabout Towards Mountain #4" },
            { "7_03_00030", "Fecal Matters - Coin in Row from Roundabout Towards Mountain #5" },
            { "7_03_00017", "Fecal Matters - Coin in Row from Roundabout Towards Cul-de-sac #1" },
            { "7_03_00018", "Fecal Matters - Coin in Row from Roundabout Towards Cul-de-sac #2" },
            { "7_03_00019", "Fecal Matters - Coin in Row from Roundabout Towards Cul-de-sac #3" },
            { "7_03_00020", "Fecal Matters - Coin in Row from Roundabout Towards Cul-de-sac #4" },
            { "7_03_00021", "Fecal Matters - Coin in Row from Roundabout Towards Cul-de-sac #5" },
            { "7_21_00005", "Fecal Matters - Cheese by Roundabout" },
            { "7_03_00023", "Fecal Matters - Coin on Road Towards Cul-de-sac #1" },
            { "7_03_00025", "Fecal Matters - Coin on Road Towards Cul-de-sac #2" },
            { "7_03_00027", "Fecal Matters - Coin on Road Towards Cul-de-sac #3" },
            { "7_03_00029", "Fecal Matters - Coin on Road Towards Cul-de-sac #4" },
            { "7_03_00031", "Fecal Matters - Coin on Road Towards Cul-de-sac #5" },
            { "7_03_00032", "Fecal Matters - Coin on Road Towards Cul-de-sac #6" },
            { "7_03_00033", "Fecal Matters - Coin on Road Towards Cul-de-sac #7" },
            { "7_03_00034", "Fecal Matters - Coin on Road Towards Cul-de-sac #8" },
            { "7_03_00035", "Fecal Matters - Coin on Road Towards Cul-de-sac #9" },
            { "7_03_00036", "Fecal Matters - Coin on Road Towards Cul-de-sac #10" },
            { "7_03_00037", "Fecal Matters - Coin on Road Towards Cul-de-sac #11" },
            { "7_03_00038", "Fecal Matters - Coin on Road Towards Cul-de-sac #12" },
            { "7_03_00039", "Fecal Matters - Coin on Road Towards Cul-de-sac #13" },
            { "7_03_00040", "Fecal Matters - Coin on Road Towards Cul-de-sac #14" },
            { "7_03_00041", "Fecal Matters - Coin on Road Towards Cul-de-sac #15" },
            { "7_03_00042", "Fecal Matters - Coin on Road Towards Cul-de-sac #16" },
            { "7_03_00043", "Fecal Matters - Coin on Road Towards Cul-de-sac #17" },
            { "7_03_00044", "Fecal Matters - Coin on Road Towards Cul-de-sac #18" },
            { "7_03_00045", "Fecal Matters - Coin on Road Towards Cul-de-sac #19" },
            { "7_21_00000", "Fecal Matters - Cheese by Cul-de-sac" },
        };

        [Description("Fecal Matters - Roundabout Hill Tier 1")]
        public static Dictionary<string, string> FecalMattersRoundaboutHillTier1 = new()
        {
            { "7_03_00046", "Fecal Matters - Coin on Hill Above Roundabout #1" },
            { "7_03_00047", "Fecal Matters - Coin on Hill Above Roundabout #2" },
            { "7_03_00049", "Fecal Matters - Coin on Hill Above Roundabout #3" },
            { "7_03_00048", "Fecal Matters - Coin on Hill Above Roundabout #4" },
            { "7_03_00050", "Fecal Matters - Coin on Hill Above Roundabout #5" },
            { "7_03_00052", "Fecal Matters - Coin on Hill Above Roundabout #6" },
            { "7_03_00051", "Fecal Matters - Coin on Hill Above Roundabout #7" },
            { "7_03_00053", "Fecal Matters - Coin on Hill Above Roundabout #8" },
        };

        // Tier 2 is part of greater "Boost or Jump" region

        [Description("Fecal Matters - Roundabout Hill Tier 3")]
        public static Dictionary<string, string> FecalMattersRoundaboutHillTier3 = new()
        {
            { "7_01_00008", "Fecal Matters - Gear - Fare from Gray Bulldog Doggo on Roundabout Hill" },
            { "7_02_00000", "Fecal Matters - Bunny - Above Roundabout" },
        };

        [Description("Fecal Matters - Boost or Jump")]
        public static Dictionary<string, string> FecalMattersBoostOrJump = new()
        {
            { "7_03_00064", "Fecal Matters - Coin on Hill Above Roundabout #9" },
            { "7_03_00063", "Fecal Matters - Coin on Hill Above Roundabout #10" },
            { "7_03_00062", "Fecal Matters - Coin on Hill Above Roundabout #11" },
            { "7_03_00079", "Fecal Matters - Coin on Ledge Above Cul-de-sac #1" },
            { "7_03_00078", "Fecal Matters - Coin on Ledge Above Cul-de-sac #2" },
            { "7_03_00077", "Fecal Matters - Coin on Ledge Above Cul-de-sac #3" },
            { "7_03_00076", "Fecal Matters - Coin on Ledge Above Cul-de-sac #4" },
            { "7_01_00003", "Fecal Matters - Gear - Ledge Above Cul-de-sac" },
            { "7_03_00074", "Fecal Matters - Coin on Ledge Above Cul-de-sac #5" },
            { "7_03_00073", "Fecal Matters - Coin on Ledge Above Cul-de-sac #6" },
            { "7_03_00072", "Fecal Matters - Coin on Ledge Above Cul-de-sac #7" },
            { "7_03_00071", "Fecal Matters - Coin on Ledge Above Cul-de-sac #8" },
            { "7_21_00003", "Fecal Matters - Cheese in Tunnel on Ramp Over Main Road" },
            { "7_03_00054", "Fecal Matters - Coin on Ramp Over Main Road #1" },
            { "7_03_00056", "Fecal Matters - Coin on Ramp Over Main Road #2" },
            { "7_03_00058", "Fecal Matters - Coin on Ramp Over Main Road #3" },
            { "7_03_00055", "Fecal Matters - Coin on Ramp Over Main Road #4" },
            { "7_03_00057", "Fecal Matters - Chest on Ramp Over Main Road" },
            { "7_03_00059", "Fecal Matters - Coin on Ramp Over Main Road #5" },
            { "7_03_00088", "Fecal Matters - Coin on Island Overlooking Main Road #1" },
            { "7_03_00091", "Fecal Matters - Coin on Island Overlooking Main Road #2" },
            { "7_03_00094", "Fecal Matters - Coin on Island Overlooking Main Road #3" },
            { "7_03_00086", "Fecal Matters - Coin on Island Overlooking Main Road #4" },
            { "7_03_00089", "Fecal Matters - Coin on Island Overlooking Main Road #5" },
            { "7_03_00092", "Fecal Matters - Coin on Island Overlooking Main Road #6" },
            { "7_03_00095", "Fecal Matters - Coin on Island Overlooking Main Road #7" },
            { "7_03_00099", "Fecal Matters - Coin on Island Overlooking Main Road #8" },
            { "7_03_00087", "Fecal Matters - Coin on Island Overlooking Main Road #9" },
            { "7_03_00090", "Fecal Matters - Coin on Island Overlooking Main Road #10" },
            { "7_03_00093", "Fecal Matters - Coin on Island Overlooking Main Road #11" },
            { "7_03_00100", "Fecal Matters - Coin on Island Overlooking Main Road #12" },
            { "7_03_00104", "Fecal Matters - Coin on Island Overlooking Main Road #13" },
            { "7_03_00096", "Fecal Matters - Coin on Island Overlooking Main Road #14" },
            { "7_03_00101", "Fecal Matters - Coin on Island Overlooking Main Road #15" },
            { "7_03_00105", "Fecal Matters - Coin on Island Overlooking Main Road #16" },
            { "7_03_00097", "Fecal Matters - Coin on Island Overlooking Main Road #17" },
            { "7_03_00102", "Fecal Matters - Coin on Island Overlooking Main Road #18" },
            { "7_03_00106", "Fecal Matters - Coin on Island Overlooking Main Road #19" },
            { "7_03_00098", "Fecal Matters - Coin on Island Overlooking Main Road #20" },
            { "7_03_00103", "Fecal Matters - Coin on Island Overlooking Main Road #21" },
            { "7_03_00128", "Fecal Matters - Coin on Island Overlooking Main Road #22" },
            { "7_03_00125", "Fecal Matters - Coin on Island Overlooking Main Road #23" },
            { "7_03_00129", "Fecal Matters - Coin on Island Overlooking Main Road #24" },
            { "7_03_00123", "Fecal Matters - Coin on Island Overlooking Main Road #25" },
            { "7_03_00126", "Fecal Matters - Coin Bag on Island Overlooking Main Road" },
            { "7_03_00130", "Fecal Matters - Coin on Island Overlooking Main Road #26" },
            { "7_03_00124", "Fecal Matters - Coin on Island Overlooking Main Road #27" },
            { "7_03_00127", "Fecal Matters - Coin on Island Overlooking Main Road #28" },
        };

        [Description("Fecal Matters - Boost")]
        public static Dictionary<string, string> FecalMattersBoost = new()
        {
            { "7_01_00006", "Fecal Matters - Gear - Center of Village Island" },
            { "7_21_00004", "Fecal Matters - Cheese on Village Island" },
            { "7_01_00007", "Fecal Matters - Gear - Fare from Gray Bulldog Doggo on Village Island" },
            { "7_01_00004", "Fecal Matters - Gear - Fire Hydrant on Mountain" },
            { "7_21_00002", "Fecal Matters - Cheese on Mountain" },
            { "7_01_00001", "Fecal Matters - Gear - Talk to Skeletrone" },
            { "7_01_00005", "Fecal Matters - Gear - House on Top of Mountain" },
            { "7_03_00084", "Fecal Matters - Coin Near Dog Bowl Hat #1" },
            { "7_03_00083", "Fecal Matters - Coin Near Dog Bowl Hat #2" },
            { "7_03_00082", "Fecal Matters - Coin Near Dog Bowl Hat #3" },
            { "7_03_00081", "Fecal Matters - Coin Near Dog Bowl Hat #4" },
            { "7_07_00019", "Purchase Dog Bowl Hat" },
            { "7_21_00001", "Fecal Matters - Cheese on Island" },
            { "7_03_00066", "Fecal Matters - Coin Near Poop Hat #1" },
            { "7_03_00067", "Fecal Matters - Coin Near Poop Hat #2" },
            { "7_03_00069", "Fecal Matters - Coin Near Poop Hat #3" },
            { "7_03_00068", "Fecal Matters - Coin Near Poop Hat #4" },
            { "7_03_00070", "Fecal Matters - Coin Near Poop Hat #5" },
            { "7_01_00002", "Fecal Matters - Gear - Homing Beacons" },
            { "7_07_00018", "Purchase Poop Hat" },
        };

        [Description("Fecal Matters - Highest Ground")]
        public static Dictionary<string, string> FecalMattersHighestGround = new()
        {
            { "7_03_00134", "Fecal Matters - Coin on Top of Mountain Above Orange Switch Block #1" },
            { "7_03_00135", "Fecal Matters - Coin on Top of Mountain Above Orange Switch Block #2" },
            { "7_03_00137", "Fecal Matters - Coin on Top of Mountain Above Orange Switch Block #3" },
            { "7_03_00145", "Fecal Matters - Coin on Top of Mountain Above Orange Switch Block #4" },
            { "7_03_00153", "Fecal Matters - Coin on Top of Mountain Above Orange Switch Block #5" },
            { "7_03_00157", "Fecal Matters - Coin on Top of Mountain Above Orange Switch Block #6" },
            { "7_03_00159", "Fecal Matters - Coin on Top of Mountain Above Orange Switch Block #7" },
            { "7_03_00160", "Fecal Matters - Coin on Top of Mountain Above Orange Switch Block #8" },
            { "7_03_00136", "Fecal Matters - Coin on Top of Mountain by Bunny #1" },
            { "7_03_00140", "Fecal Matters - Coin on Top of Mountain by Bunny #2" },
            { "7_03_00139", "Fecal Matters - Coin on Top of Mountain by Bunny #3" },
            { "7_03_00138", "Fecal Matters - Coin on Top of Mountain by Bunny #4" },
            { "7_03_00144", "Fecal Matters - Coin on Top of Mountain by Bunny #5" },
            { "7_03_00143", "Fecal Matters - Coin Bag on Top of Mountain by Bunny #1" },
            { "7_03_00142", "Fecal Matters - Coin on Top of Mountain by Bunny #6" },
            { "7_03_00148", "Fecal Matters - Coin on Top of Mountain by Bunny #7" },
            { "7_02_00002", "Fecal Matters - Bunny - On Top of Mountain" },
            { "7_03_00146", "Fecal Matters - Coin on Top of Mountain by Bunny #8" },
            { "7_03_00152", "Fecal Matters - Coin on Top of Mountain by Bunny #9" },
            { "7_03_00151", "Fecal Matters - Coin Bag on Top of Mountain by Bunny #2" },
            { "7_03_00150", "Fecal Matters - Coin on Top of Mountain by Bunny #10" },
            { "7_03_00156", "Fecal Matters - Coin on Top of Mountain by Bunny #11" },
            { "7_03_00155", "Fecal Matters - Coin on Top of Mountain by Bunny #12" },
            { "7_03_00154", "Fecal Matters - Coin on Top of Mountain by Bunny #13" },
            { "7_03_00158", "Fecal Matters - Coin on Top of Mountain by Bunny #14" },
            { "7_02_00001", "Fecal Matters - Bunny - Off Cliff" },
            { "7_03_00122", "Fecal Matters - Coin on Narrow Cliff #1" },
            { "7_03_00121", "Fecal Matters - Coin on Narrow Cliff #2" },
            { "7_03_00120", "Fecal Matters - Coin on Narrow Cliff #3" },
            { "7_03_00119", "Fecal Matters - Coin on Narrow Cliff #4" },
            { "7_03_00118", "Fecal Matters - Coin on Narrow Cliff #5" },
            { "7_03_00117", "Fecal Matters - Coin on Narrow Cliff #6" },
            { "7_03_00116", "Fecal Matters - Coin on Narrow Cliff #7" },
            { "7_03_00115", "Fecal Matters - Coin on Narrow Cliff #8" },
            { "7_03_00114", "Fecal Matters - Coin on Narrow Cliff #9" },
            { "7_03_00113", "Fecal Matters - Coin on Narrow Cliff #10" },
            { "7_03_00112", "Fecal Matters - Coin on Narrow Cliff #11" },
            { "7_03_00111", "Fecal Matters - Coin on Narrow Cliff #12" },
            { "7_03_00110", "Fecal Matters - Coin on Narrow Cliff #13" },
            { "7_01_00000", "Fecal Matters - Gear - On Narrow Cliff" },
        };

        public static Dictionary<string, string> FecalMattersSpecialRules = new()
        {
            { "Fecal Matters - Gear - Fare from Gray Bulldog Doggo on Roundabout Hill", $"{{{GetDescription(nameof(FecalMattersBoost))}}}" },
            { "Fecal Matters - Gear - Fare from Gray Bulldog Doggo on Village Island", "X1/J2/OS & X1/J1" },
        };

        #endregion

        #region Flushed Away
        
        [Description("Flushed Away - Starting Area")]
        public static Dictionary<string, string> FlushedAwayStartingArea = new()
        {
            { "8_03_00382", "Flushed Away - Coin in Sewage Stream from Starting Area #1" },
            { "8_03_00381", "Flushed Away - Coin in Sewage Stream from Starting Area #2" },
            { "8_03_00379", "Flushed Away - Coin in Sewage Stream from Starting Area #3" },
            { "8_03_00378", "Flushed Away - Coin in Sewage Stream from Starting Area #4" },
            { "8_03_00377", "Flushed Away - Coin in Sewage Stream from Starting Area #5" },
            { "8_03_00376", "Flushed Away - Coin in Sewage Stream from Starting Area #6" },
            { "8_03_00375", "Flushed Away - Coin in Sewage Stream from Starting Area #7" },
            { "8_03_00374", "Flushed Away - Coin in Sewage Stream from Starting Area #8" },
            { "8_03_00373", "Flushed Away - Coin in Sewage Stream from Starting Area #9" },
            { "8_03_00372", "Flushed Away - Coin in Sewage Stream from Starting Area #10" },
            { "8_03_00364", "Flushed Away - Coin in Sewage Stream from Starting Area #11" },
            { "8_03_00365", "Flushed Away - Coin in Sewage Stream from Starting Area #12" },
            { "8_03_00366", "Flushed Away - Coin in Sewage Stream from Starting Area #13" },
            { "8_03_00367", "Flushed Away - Coin in Sewage Stream from Starting Area #14" },
            { "8_03_00368", "Flushed Away - Coin in Sewage Stream from Starting Area #15" },
            { "8_03_00369", "Flushed Away - Coin in Sewage Stream from Starting Area #16" },
            { "8_03_00370", "Flushed Away - Coin in Sewage Stream from Starting Area #17" },
            { "8_03_00371", "Flushed Away - Coin in Sewage Stream from Starting Area #18" },
            { "8_03_00354", "Flushed Away - Coin in Sewage Stream Left of Creature Triangle #1" },
            { "8_03_00356", "Flushed Away - Coin in Sewage Stream Left of Creature Triangle #2" },
            { "8_03_00358", "Flushed Away - Coin in Sewage Stream Left of Creature Triangle #3" },
            { "8_03_00360", "Flushed Away - Coin in Sewage Stream Left of Creature Triangle #4" },
            { "8_03_00362", "Flushed Away - Coin in Sewage Stream Left of Creature Triangle #5" },
            { "8_03_00353", "Flushed Away - Coin in Sewage Stream Right of Creature Triangle #1" },
            { "8_03_00355", "Flushed Away - Coin in Sewage Stream Right of Creature Triangle #2" },
            { "8_03_00357", "Flushed Away - Coin in Sewage Stream Right of Creature Triangle #3" },
            { "8_03_00359", "Flushed Away - Coin in Sewage Stream Right of Creature Triangle #4" },
            { "8_03_00361", "Flushed Away - Coin in Sewage Stream Right of Creature Triangle #5" },
            { "8_03_00307", "Flushed Away - Coin in Sewage Stream Right of Gear Pipe #1" },
            { "8_03_00306", "Flushed Away - Coin in Sewage Stream Right of Gear Pipe #2" },
            { "8_03_00305", "Flushed Away - Coin in Sewage Stream Right of Gear Pipe #3" },
            { "8_03_00310", "Flushed Away - Coin in Sewage Stream Right of Gear Pipe #4" },
            { "8_03_00309", "Flushed Away - Coin in Sewage Stream Right of Gear Pipe #5" },
            { "8_03_00308", "Flushed Away - Coin in Sewage Stream Right of Gear Pipe #6" },
            { "8_03_00313", "Flushed Away - Coin in Sewage Stream Right of Gear Pipe #7" },
            { "8_03_00312", "Flushed Away - Coin in Sewage Stream Right of Gear Pipe #8" },
            { "8_03_00311", "Flushed Away - Coin in Sewage Stream Right of Gear Pipe #9" },
            { "8_03_00316", "Flushed Away - Coin in Sewage Stream Right of Gear Pipe #10" },
            { "8_03_00315", "Flushed Away - Coin in Sewage Stream Right of Gear Pipe #11" },
            { "8_03_00314", "Flushed Away - Coin in Sewage Stream Right of Gear Pipe #12" },
            { "8_03_00319", "Flushed Away - Coin in Sewage Stream Right of Gear Pipe #13" },
            { "8_03_00318", "Flushed Away - Coin in Sewage Stream Right of Gear Pipe #14" },
            { "8_03_00317", "Flushed Away - Coin in Sewage Stream Right of Gear Pipe #15" },
            { "8_03_00320", "Flushed Away - Coin in Sewage Stream Left of Diagonal Creatures #1" },
            { "8_03_00321", "Flushed Away - Coin in Sewage Stream Left of Diagonal Creatures #2" },
            { "8_03_00322", "Flushed Away - Coin in Sewage Stream Left of Diagonal Creatures #3" },
            { "8_03_00323", "Flushed Away - Coin in Sewage Stream Left of Diagonal Creatures #4" },
            { "8_03_00324", "Flushed Away - Coin in Sewage Stream Left of Diagonal Creatures #5" },
            { "8_03_00325", "Flushed Away - Coin in Sewage Stream Leading to Bunny Ramp #1" },
            { "8_03_00326", "Flushed Away - Coin in Sewage Stream Leading to Bunny Ramp #2" },
            { "8_03_00327", "Flushed Away - Coin in Sewage Stream Leading to Bunny Ramp #3" },
            { "8_03_00328", "Flushed Away - Coin in Sewage Stream Leading to Bunny Ramp #4" },
            { "8_03_00329", "Flushed Away - Coin in Sewage Stream Leading to Bunny Ramp #5" },
            { "8_03_00330", "Flushed Away - Coin in Sewage Stream Leading to Bunny Ramp #6" },
            { "8_03_00331", "Flushed Away - Coin in Sewage Stream Leading to Bunny Ramp #7" },
            { "8_03_00332", "Flushed Away - Coin in Sewage Stream Leading to Bunny Ramp #8" },
            { "8_03_00333", "Flushed Away - Coin in Sewage Stream Leading to Bunny Ramp #9" },
            
            // Special Rules
            { "8_02_00000", "Flushed Away - Bunny - Above the Sewer Creatures" },
        };

        [Description("Flushed Away - Path Surrounding Starting Area")]
        public static Dictionary<string, string> FlushedAwayPathSurroundingStartingArea = new()
        {
            { "8_03_00417", "Flushed Away - Coin Bag on Right Side of Entrance Area" },
            { "8_03_00415", "Flushed Away - Coin on Right Side of Entrance Area #1" },
            { "8_03_00413", "Flushed Away - Coin on Right Side of Entrance Area #2" },
            { "8_03_00411", "Flushed Away - Coin on Right Side of Entrance Area #3" },
            { "8_03_00409", "Flushed Away - Coin on Right Side of Entrance Area #4" },
            { "8_03_00407", "Flushed Away - Coin on Right Side of Entrance Area #5" },
            { "8_03_00405", "Flushed Away - Coin on Right Side of Entrance Area #6" },
            { "8_03_00403", "Flushed Away - Coin on Right Side of Entrance Area #7" },
            { "8_03_00401", "Flushed Away - Coin on Right Side of Entrance Area #8" },
            { "8_03_00399", "Flushed Away - Coin on Right Side of Entrance Area #9" },
            { "8_03_00397", "Flushed Away - Coin on Right Side of Entrance Area #10" },
            { "8_03_00395", "Flushed Away - Coin on Right Side of Entrance Area #11" },
            { "8_03_00393", "Flushed Away - Coin on Right Side of Entrance Area #12" },
            { "8_03_00383", "Flushed Away - Coin on Right Side of Entrance Area #13" },
            { "8_03_00384", "Flushed Away - Coin on Right Side of Entrance Area #14" },
            { "8_03_00385", "Flushed Away - Coin on Right Side of Entrance Area #15" },
            { "8_03_00386", "Flushed Away - Coin on Right Side of Entrance Area #16" },
            { "8_03_00387", "Flushed Away - Coin on Right Side of Entrance Area #17" },
            { "8_03_00418", "Flushed Away - Coin Bag on Left Side of Entrance Area" },
            { "8_03_00416", "Flushed Away - Coin on Left Side of Entrance Area #1" },
            { "8_03_00414", "Flushed Away - Coin on Left Side of Entrance Area #2" },
            { "8_03_00412", "Flushed Away - Coin on Left Side of Entrance Area #3" },
            { "8_03_00410", "Flushed Away - Coin on Left Side of Entrance Area #4" },
            { "8_03_00408", "Flushed Away - Coin on Left Side of Entrance Area #5" },
            { "8_03_00406", "Flushed Away - Coin on Left Side of Entrance Area #6" },
            { "8_03_00404", "Flushed Away - Coin on Left Side of Entrance Area #7" },
            { "8_03_00402", "Flushed Away - Coin on Left Side of Entrance Area #8" },
            { "8_03_00400", "Flushed Away - Coin on Left Side of Entrance Area #9" },
            { "8_03_00398", "Flushed Away - Coin on Left Side of Entrance Area #10" },
            { "8_03_00396", "Flushed Away - Coin on Left Side of Entrance Area #11" },
            { "8_03_00394", "Flushed Away - Coin on Left Side of Entrance Area #12" },
            { "8_03_00392", "Flushed Away - Coin on Left Side of Entrance Area #13" },
            { "8_03_00391", "Flushed Away - Coin on Left Side of Entrance Area #14" },
            { "8_03_00390", "Flushed Away - Coin on Left Side of Entrance Area #15" },
            { "8_03_00389", "Flushed Away - Coin on Left Side of Entrance Area #16" },
            { "8_03_00388", "Flushed Away - Coin on Left Side of Entrance Area #17" },
        };
        
        [Description("Flushed Away - Pipe Above Starting Area")]
        public static Dictionary<string, string> FlushedAwayPipeAboveStartingArea = new()
        {
            { "8_21_00001", "Flushed Away - Cheese on Pipe Above Entrance Area" },
        };

        [Description("Flushed Away - Ledge Above Starting Area")]
        public static Dictionary<string, string> FlushedAwayLedgeAboveStartingArea = new()
        {
            { "8_03_00419", "Flushed Away - Coin on Ledge Above Entrance Area #1" },
            { "8_03_00420", "Flushed Away - Coin on Ledge Above Entrance Area #2" },
            { "8_03_00421", "Flushed Away - Coin on Ledge Above Entrance Area #3" },
            { "8_03_00422", "Flushed Away - Coin on Ledge Above Entrance Area #4" },
            { "8_03_00423", "Flushed Away - Coin on Ledge Above Entrance Area #5" },
            { "8_01_00001", "Flushed Away - Gear - On Ledge Above Entrance Area" },
            { "8_03_00427", "Flushed Away - Coin on Ledge Above Entrance Area #6" },
            { "8_03_00428", "Flushed Away - Coin on Ledge Above Entrance Area #7" },
            { "8_03_00429", "Flushed Away - Coin on Ledge Above Entrance Area #8" },
            { "8_03_00430", "Flushed Away - Coin on Ledge Above Entrance Area #9" },
            { "8_03_00431", "Flushed Away - Coin on Ledge Above Entrance Area #10" },
        };

        [Description("Flushed Away - Pipe to Upper Starting Area")]
        public static Dictionary<string, string> FlushedAwayPipeToUpperStartingArea = new()
        {
            { "8_01_00000", "Flushed Away - Gear - Pipe in Starting Sewage Stream" }
        };

        [Description("Flushed Away - Checkpoint Area")]
        public static Dictionary<string, string> FlushedAwayCheckpointArea = new()
        {
            { "8_21_00000", "Flushed Away - Cheese on Checkpoint Platform" },
            { "8_09_00920", "Flushed Away - Checkpoint" },
            { "8_03_00299", "Flushed Away - Coin in Sewage Path Right of Checkpoint #1" },
            { "8_03_00298", "Flushed Away - Coin in Sewage Path Right of Checkpoint #2" },
            { "8_03_00297", "Flushed Away - Coin in Sewage Path Right of Checkpoint #3" },
            { "8_03_00296", "Flushed Away - Coin in Sewage Path Right of Checkpoint #4" },
            { "8_03_00295", "Flushed Away - Coin in Sewage Path Right of Checkpoint #5" },
            { "8_03_00294", "Flushed Away - Coin in Sewage Path Right of Checkpoint #6" },
            { "8_03_00293", "Flushed Away - Coin in Sewage Path Right of Checkpoint #7" },
            { "8_03_00292", "Flushed Away - Coin in Sewage Path Right of Checkpoint #8" },
            { "8_03_00291", "Flushed Away - Coin in Sewage Path Right of Checkpoint #9" },
            { "8_03_00290", "Flushed Away - Coin in Sewage Path Right of Checkpoint #10" },
            { "8_03_00288", "Flushed Away - Coin Before Sewage Ramps #1" },
            { "8_03_00287", "Flushed Away - Coin Before Sewage Ramps #2" },
            { "8_03_00300", "Flushed Away - Coin in Sewage Path in Front of Checkpoint #1" },
            { "8_03_00301", "Flushed Away - Coin in Sewage Path in Front of Checkpoint #2" },
            { "8_03_00302", "Flushed Away - Coin in Sewage Path in Front of Checkpoint #3" },
            { "8_03_00303", "Flushed Away - Coin in Sewage Path in Front of Checkpoint #4" },
            { "8_03_00304", "Flushed Away - Coin in Sewage Path in Front of Checkpoint #5" },
            { "8_03_00263", "Flushed Away - Coin on Side Pathway Before Skeletrone Dance Party #1" },
            { "8_03_00256", "Flushed Away - Coin on Side Pathway Before Skeletrone Dance Party #2" },
            { "8_03_00264", "Flushed Away - Coin on Side Pathway Before Skeletrone Dance Party #3" },
            { "8_03_00257", "Flushed Away - Coin on Side Pathway Before Skeletrone Dance Party #4" },
            { "8_03_00265", "Flushed Away - Coin on Side Pathway Before Skeletrone Dance Party #5" },
            { "8_03_00258", "Flushed Away - Coin on Side Pathway Before Skeletrone Dance Party #6" },
            { "8_03_00259", "Flushed Away - Coin on Side Pathway Before Skeletrone Dance Party #7" },
            { "8_03_00260", "Flushed Away - Coin on Side Pathway Before Skeletrone Dance Party #8" },
            { "8_03_00261", "Flushed Away - Coin on Side Pathway Before Skeletrone Dance Party #9" },
            { "8_03_00266", "Flushed Away - Coin on Side Pathway Before Skeletrone Dance Party #10" },
            { "8_03_00262", "Flushed Away - Coin on Side Pathway Before Skeletrone Dance Party #11" },
            { "8_03_00267", "Flushed Away - Coin on Side Pathway Before Skeletrone Dance Party #12" },
            { "8_03_00269", "Flushed Away - Coin on Side Pathway Before Skeletrone Dance Party #13" },
            { "8_03_00268", "Flushed Away - Coin on Side Pathway Before Skeletrone Dance Party #14" },
            { "8_03_00270", "Flushed Away - Coin on Side Pathway Before Skeletrone Dance Party #15" },
            { "8_03_00238", "Flushed Away - Coin in Sewage by Skeletrone Dance Party #1" },
            { "8_03_00239", "Flushed Away - Coin in Sewage by Skeletrone Dance Party #2" },
            { "8_03_00240", "Flushed Away - Coin in Sewage by Skeletrone Dance Party #3" },
            { "8_03_00241", "Flushed Away - Coin in Sewage by Skeletrone Dance Party #4" },
            { "8_03_00242", "Flushed Away - Coin in Sewage by Skeletrone Dance Party #5" },
            { "8_03_00243", "Flushed Away - Coin in Sewage by Skeletrone Dance Party #6" },
            { "8_03_00244", "Flushed Away - Coin in Sewage by Skeletrone Dance Party #7" },
            { "8_03_00248", "Flushed Away - Coin in Sewage Path Right After Skeletrone Dance Party #1" },
            { "8_03_00247", "Flushed Away - Coin in Sewage Path Right After Skeletrone Dance Party #2" },
            { "8_03_00246", "Flushed Away - Coin in Sewage Path Right After Skeletrone Dance Party #3" },
            { "8_03_00245", "Flushed Away - Coin in Sewage Path Right After Skeletrone Dance Party #4" },
            { "8_03_00229", "Flushed Away - Coin in Sewage Path Right After Skeletrone Dance Party #5" },
            { "8_03_00228", "Flushed Away - Coin in Sewage Path Right After Skeletrone Dance Party #6" },
            { "8_03_00227", "Flushed Away - Coin in Sewage Path Right After Skeletrone Dance Party #7" },
            { "8_03_00226", "Flushed Away - Coin in Sewage Path Right After Skeletrone Dance Party #8" },
            { "8_03_00225", "Flushed Away - Coin in Sewage Path Right After Skeletrone Dance Party #9" },
            { "8_03_00112", "Flushed Away - Coin in Sewage Path Right After Skeletrone Dance Party #10" },
            { "8_03_00111", "Flushed Away - Coin in Sewage Path Right After Skeletrone Dance Party #11" },
            { "8_03_00108", "Flushed Away - Coin in Sewage Path Right After Skeletrone Dance Party #12" },
            { "8_03_00107", "Flushed Away - Coin in Sewage Path Right After Skeletrone Dance Party #13" },
            { "8_03_00101", "Flushed Away - Coin in Sewage Path Right After Skeletrone Dance Party #14" },
            { "8_03_00249", "Flushed Away - Coin in Sewage Path Left After Skeletrone Dance Party #1" },
            { "8_03_00250", "Flushed Away - Coin in Sewage Path Left After Skeletrone Dance Party #2" },
            { "8_03_00251", "Flushed Away - Coin in Sewage Path Left After Skeletrone Dance Party #3" },
            { "8_03_00252", "Flushed Away - Coin in Sewage Path Left After Skeletrone Dance Party #4" },
            { "8_03_00253", "Flushed Away - Coin in Sewage Path Left After Skeletrone Dance Party #5" },
            { "8_03_00230", "Flushed Away - Coin in Sewage Path Left After Skeletrone Dance Party #6" },
            { "8_03_00231", "Flushed Away - Coin in Sewage Path Left After Skeletrone Dance Party #7" },
            { "8_03_00232", "Flushed Away - Coin in Sewage Path Left After Skeletrone Dance Party #8" },
            { "8_03_00233", "Flushed Away - Coin in Sewage Path Left After Skeletrone Dance Party #9" },
            { "8_03_00234", "Flushed Away - Coin in Sewage Path Left After Skeletrone Dance Party #10" },
            { "8_03_00189", "Flushed Away - Coin in Sewage Path Left After Skeletrone Dance Party #11" },
            { "8_03_00188", "Flushed Away - Coin in Sewage Path Left After Skeletrone Dance Party #12" },
            { "8_03_00187", "Flushed Away - Coin in Sewage Path Left After Skeletrone Dance Party #13" },
            { "8_03_00186", "Flushed Away - Coin in Sewage Path Left After Skeletrone Dance Party #14" },
            { "8_03_00185", "Flushed Away - Coin in Sewage Path Left After Skeletrone Dance Party #15" },
            { "8_21_00006", "Flushed Away - Cheese After Left Sewage Path After Skeletrone Dance Party" },
            { "8_03_00204", "Flushed Away - Coin Near Toilet Hat #1" },
            { "8_03_00203", "Flushed Away - Coin Near Toilet Hat #2" },
            { "8_03_00202", "Flushed Away - Coin Near Toilet Hat #3" },
            { "8_03_00201", "Flushed Away - Coin Near Toilet Hat #4" },
            { "8_03_00200", "Flushed Away - Coin Near Toilet Hat #5" },
            { "8_03_00199", "Flushed Away - Coin Near Toilet Hat #6" },
            { "8_03_00198", "Flushed Away - Coin Near Toilet Hat #7" },
            { "8_07_00020", "Purchase Toilet Hat" },
            { "8_03_00179", "Flushed Away - Coin in Sewage Before Pillar Gear #1" },
            { "8_03_00180", "Flushed Away - Coin in Sewage Before Pillar Gear #2" },
            { "8_03_00181", "Flushed Away - Coin in Sewage Before Pillar Gear #3" },
            { "8_03_00182", "Flushed Away - Coin in Sewage Before Pillar Gear #4" },
            { "8_03_00183", "Flushed Away - Coin in Sewage Before Pillar Gear #5" },
            { "8_03_00131", "Flushed Away - Coin in Sewage Left of Pillar Gear #1" },
            { "8_03_00133", "Flushed Away - Coin in Sewage Left of Pillar Gear #2" },
            { "8_03_00135", "Flushed Away - Coin in Sewage Left of Pillar Gear #3" },
            { "8_03_00137", "Flushed Away - Coin in Sewage Left of Pillar Gear #4" },
            { "8_03_00139", "Flushed Away - Coin in Sewage Left of Pillar Gear #5" },
            { "8_03_00130", "Flushed Away - Coin in Sewage Right of Pillar Gear #1" },
            { "8_03_00132", "Flushed Away - Coin in Sewage Right of Pillar Gear #2" },
            { "8_03_00134", "Flushed Away - Coin in Sewage Right of Pillar Gear #3" },
            { "8_03_00136", "Flushed Away - Coin in Sewage Right of Pillar Gear #4" },
            { "8_03_00138", "Flushed Away - Coin in Sewage Right of Pillar Gear #5" },
            { "8_03_00140", "Flushed Away - Coin in Sewage After Pillar Gear #1" },
            { "8_03_00141", "Flushed Away - Coin in Sewage After Pillar Gear #2" },
            { "8_03_00142", "Flushed Away - Coin in Sewage After Pillar Gear #3" },
            { "8_03_00218", "Flushed Away - Coin in Sewage Path to Alligator Room #1" },
            { "8_03_00217", "Flushed Away - Coin in Sewage Path to Alligator Room #2" },
            { "8_03_00216", "Flushed Away - Coin in Sewage Path to Alligator Room #3" },
            { "8_03_00215", "Flushed Away - Coin in Sewage Path to Alligator Room #4" },
            { "8_03_00214", "Flushed Away - Coin in Sewage Path to Alligator Room #5" },
            { "8_03_00213", "Flushed Away - Coin in Sewage Path to Alligator Room #6" },
            { "8_03_00212", "Flushed Away - Coin in Sewage Path to Alligator Room #7" },
            { "8_03_00211", "Flushed Away - Coin in Sewage Path to Alligator Room #8" },
            { "8_03_00210", "Flushed Away - Coin in Sewage Path to Alligator Room #9" },
            { "8_03_00209", "Flushed Away - Coin in Sewage Path to Alligator Room #10" },
            { "8_03_00190", "Flushed Away - Coin in Sewage Path to Alligator Room #11" },
            { "8_03_00191", "Flushed Away - Coin in Sewage Path to Alligator Room #12" },
            { "8_03_00192", "Flushed Away - Coin in Sewage Path to Alligator Room #13" },
            { "8_03_00193", "Flushed Away - Coin in Sewage Path to Alligator Room #14" },
            { "8_03_00194", "Flushed Away - Coin in Sewage Path to Alligator Room #15" },
            { "8_03_00154", "Flushed Away - Coin in Sewage Path to Alligator Room #16" },
            { "8_03_00153", "Flushed Away - Coin in Sewage Path to Alligator Room #17" },
            { "8_03_00152", "Flushed Away - Coin in Sewage Path to Alligator Room #18" },
            { "8_03_00151", "Flushed Away - Coin in Sewage Path to Alligator Room #19" },
            { "8_03_00150", "Flushed Away - Coin in Sewage Path to Alligator Room #20" },
            { "8_03_00145", "Flushed Away - Coin in Sewage Path to Alligator Room #21" },
            { "8_03_00146", "Flushed Away - Coin in Sewage Path to Alligator Room #22" },
            { "8_03_00147", "Flushed Away - Coin in Sewage Path to Alligator Room #23" },
            { "8_03_00148", "Flushed Away - Coin in Sewage Path to Alligator Room #24" },
            { "8_03_00149", "Flushed Away - Coin in Sewage Path to Alligator Room #25" },
            { "8_03_00155", "Flushed Away - Coin Surrounding Gear in Alligator Room #1" },
            { "8_03_00158", "Flushed Away - Coin Surrounding Gear in Alligator Room #2" },
            { "8_03_00161", "Flushed Away - Coin Surrounding Gear in Alligator Room #3" },
            { "8_03_00156", "Flushed Away - Coin Surrounding Gear in Alligator Room #4" },
            { "8_01_00004", "Flushed Away - Gear - In Alligator Room" },
            { "8_03_00162", "Flushed Away - Coin Surrounding Gear in Alligator Room #5" },
            { "8_03_00157", "Flushed Away - Coin Surrounding Gear in Alligator Room #6" },
            { "8_03_00160", "Flushed Away - Coin Surrounding Gear in Alligator Room #7" },
            { "8_03_00163", "Flushed Away - Coin Surrounding Gear in Alligator Room #8" },
            { "8_21_00003", "Flushed Away - Cheese in Alligator Room" },
            { "8_03_00219", "Flushed Away - Coin in Sewage Path Towards Bunny Waterfall #1" },
            { "8_03_00220", "Flushed Away - Coin in Sewage Path Towards Bunny Waterfall #2" },
            { "8_03_00221", "Flushed Away - Coin in Sewage Path Towards Bunny Waterfall #3" },
            { "8_03_00222", "Flushed Away - Coin in Sewage Path Towards Bunny Waterfall #4" },
            { "8_03_00223", "Flushed Away - Coin in Sewage Path Towards Bunny Waterfall #5" },
            { "8_03_00119", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #1" },
            { "8_03_00116", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #2" },
            { "8_03_00115", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #3" },
            { "8_03_00113", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #4" },
            { "8_03_00114", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #5" },
            { "8_03_00117", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #6" },
            { "8_03_00118", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #7" },
            { "8_03_00120", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #8" },
            { "8_03_00121", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #9" },
            { "8_03_00122", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #10" },
            { "8_03_00123", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #11" },
            { "8_03_00124", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #12" },
            { "8_03_00125", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #13" },
            { "8_03_00126", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #14" },
            { "8_03_00128", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #15" },
            { "8_03_00127", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #16" },
            { "8_03_00106", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #17" },
            { "8_03_00105", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #18" },
            { "8_03_00104", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #19" },
            { "8_03_00103", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #20" },
            { "8_03_00102", "Flushed Away - Coin in Sewage Path After Bunny Waterfall #21" },
            // Really needs jump in nonexpert
            { "8_07_00021", "Purchase Bone Fish Hat" },
            // Requires either jump, expert boost2, or expert2 alligator pushes
            { "8_03_00196", "Flushed Away - Chest on Pipe in Alligator Room" },
            // Can be obtained moveless by falling from the ledge above rather than in the river
            { "8_02_00001", "Flushed Away - Bunny - Behind Waterfall" },
            // Slightly too high to grab without jump. Also can boost to it though this is less obvious
            { "8_01_00002", "Flushed Away - Gear - Skeletrone Dance Party" },
        };

        [Description("Flushed Away - High Ground Near Checkpoint")]
        public static Dictionary<string, string> FlushedAwayHighGroundAroundCheckpoint = new()
        {
            { "8_03_00347", "Flushed Away - Coin on Roof Near Checkpoint" },
            { "8_03_00342", "Flushed Away - Coin Behind Doggo Near Checkpoint #1" },
            { "8_03_00341", "Flushed Away - Coin Behind Doggo Near Checkpoint #2" },
            { "8_03_00340", "Flushed Away - Coin Behind Doggo Near Checkpoint #3" },
            // These two are obtainable with just boost but are much easier with jump. Expert special rule
            { "8_03_00352", "Flushed Away - Coin Bag on Roof Near Checkpoint" },
            { "8_03_00351", "Flushed Away - Chest on Roof Near Checkpoint" },
        };

        [Description("Flushed Away - Sewage Ramps")]
        public static Dictionary<string, string> FlushedAwaySewageRamps = new()
        {
            { "8_03_00273", "Flushed Away - Coin on Sewage Ramps #1" },
            { "8_03_00274", "Flushed Away - Coin on Sewage Ramps #2" },
            { "8_03_00281", "Flushed Away - Coin on Sewage Ramps #3" },
            { "8_03_00282", "Flushed Away - Coin on Sewage Ramps #4" },
            { "8_03_00284", "Flushed Away - Coin on Sewage Ramps #5" },
            { "8_03_00335", "Flushed Away - Coin on Sewage Ramps #6" },
        };

        [Description("Flushed Away - After Sewage Ramps")]
        public static Dictionary<string, string> FlushedAwayAfterSewageRamps = new()
        {
            { "8_03_00283", "Flushed Away - Coin After Sewage Ramps #1" },
            { "8_03_00334", "Flushed Away - Coin After Sewage Ramps #2" },
            { "8_03_00336", "Flushed Away - Coin After Sewage Ramps #3" },
            { "8_03_00345", "Flushed Away - Coin After Sewage Ramps #4" },
            { "8_03_00346", "Flushed Away - Coin After Sewage Ramps #5" },
            { "8_21_00004", "Flushed Away - Cheese After Sewage Ramps" },
            { "8_01_00005", "Flushed Away - Gear - After Sewage Ramps" },
        };

        [Description("Flushed Away - Below Sewage Jumps")]
        public static Dictionary<string, string> FlushedAwayBelowSewageRamps = new()
        {
            { "8_03_00069", "Flushed Away - Coin Below Sewage Ramps #1" },
            { "8_03_00070", "Flushed Away - Coin Below Sewage Ramps #2" },
            { "8_03_00071", "Flushed Away - Coin Below Sewage Ramps #3" },
            { "8_03_00072", "Flushed Away - Coin Below Sewage Ramps #4" },
            { "8_03_00075", "Flushed Away - Coin Below Sewage Ramps #5" },
            { "8_03_00077", "Flushed Away - Coin Below Sewage Ramps #6" },
            { "8_03_00079", "Flushed Away - Coin Below Sewage Ramps #7" },
            { "8_03_00080", "Flushed Away - Coin Below Sewage Ramps #8" },
            { "8_03_00081", "Flushed Away - Coin Below Sewage Ramps #9" },
            { "8_03_00082", "Flushed Away - Coin Below Sewage Ramps #10" },
            { "8_03_00083", "Flushed Away - Coin Below Sewage Ramps #11" },
            { "8_03_00084", "Flushed Away - Coin Below Sewage Ramps #12" },
            { "8_03_00085", "Flushed Away - Coin Below Sewage Ramps #13" },
            { "8_03_00078", "Flushed Away - Coin Below Sewage Ramps #14" },
            { "8_03_00076", "Flushed Away - Coin Below Sewage Ramps #15" },
            { "8_03_00074", "Flushed Away - Coin Bag Below Sewage Ramps" },
            { "8_03_00066", "Flushed Away - Coin Below Sewage Ramps #16" },
            { "8_03_00064", "Flushed Away - Coin Below Sewage Ramps #17" },
            { "8_03_00059", "Flushed Away - Coin Below Sewage Ramps #18" },
            { "8_03_00060", "Flushed Away - Coin Below Sewage Ramps #19" },
            { "8_03_00061", "Flushed Away - Coin Below Sewage Ramps #20" },
            { "8_03_00062", "Flushed Away - Coin Below Sewage Ramps #21" },
            { "8_03_00063", "Flushed Away - Coin Below Sewage Ramps #22" },
            { "8_03_00065", "Flushed Away - Coin Below Sewage Ramps #23" },
            { "8_03_00067", "Flushed Away - Coin Below Sewage Ramps #24" },
            { "8_03_00023", "Flushed Away - Coin Below Sewage Ramps #25" },
            { "8_03_00024", "Flushed Away - Coin Below Sewage Ramps #26" },
            { "8_03_00025", "Flushed Away - Coin Below Sewage Ramps #27" },
            { "8_03_00026", "Flushed Away - Coin Below Sewage Ramps #28" },
            { "8_03_00027", "Flushed Away - Coin Below Sewage Ramps #29" },
            { "8_03_00028", "Flushed Away - Coin Below Sewage Ramps #30" },
            { "8_03_00029", "Flushed Away - Coin Below Sewage Ramps #31" },
            { "8_03_00030", "Flushed Away - Coin Below Sewage Ramps #32" },
            { "8_03_00031", "Flushed Away - Coin Below Sewage Ramps #33" },
        };

        [Description("Flushed Away - Sewage Path from Ramp Room to Central Drain")]
        public static Dictionary<string, string> FlushedAwayPathFromRampsToCentralDrain = new()
        {
            { "8_03_00000", "Flushed Away - Coin in Sewage Path from Ramp Room to Central Drain #1" },
            { "8_03_00001", "Flushed Away - Coin in Sewage Path from Ramp Room to Central Drain #2" },
            { "8_03_00002", "Flushed Away - Coin in Sewage Path from Ramp Room to Central Drain #3" },
            { "8_03_00003", "Flushed Away - Coin in Sewage Path from Ramp Room to Central Drain #4" },
            { "8_03_00004", "Flushed Away - Coin in Sewage Path from Ramp Room to Central Drain #5" },
        };

        [Description("Flushed Away - Gear Pillar")]
        public static Dictionary<string, string> FlushedAwayGearPillar = new()
        {
            { "8_03_00165", "Flushed Away - Coin on Pillar Surrounding Gear #1" },
            { "8_03_00168", "Flushed Away - Coin on Pillar Surrounding Gear #2" },
            { "8_03_00167", "Flushed Away - Coin on Pillar Surrounding Gear #3" },
            { "8_03_00166", "Flushed Away - Coin on Pillar Surrounding Gear #4" },
            { "8_03_00173", "Flushed Away - Coin on Pillar Surrounding Gear #5" },
            { "8_03_00172", "Flushed Away - Coin on Pillar Surrounding Gear #6" },
            { "8_01_00003", "Flushed Away - Gear - On Pillar" },
            { "8_03_00170", "Flushed Away - Coin on Pillar Surrounding Gear #7" },
            { "8_03_00169", "Flushed Away - Coin on Pillar Surrounding Gear #8" },
            { "8_03_00176", "Flushed Away - Coin on Pillar Surrounding Gear #9" },
            { "8_03_00175", "Flushed Away - Coin on Pillar Surrounding Gear #10" },
            { "8_03_00174", "Flushed Away - Coin on Pillar Surrounding Gear #11" },
            { "8_03_00177", "Flushed Away - Coin on Pillar Surrounding Gear #12" },
        };


        [Description("Flushed Away - Central Drain")]
        public static Dictionary<string, string> FlushedAwayCentralDrain = new()
        {
            { "8_03_00006", "Flushed Away - Coin Behind Central Drain Skeleton Shacks Near Exit Pipe #1" },
            { "8_03_00007", "Flushed Away - Coin Behind Central Drain Skeleton Shacks Near Exit Pipe #2" },
            { "8_03_00008", "Flushed Away - Coin Behind Central Drain Skeleton Shacks Near Exit Pipe #3" },
            { "8_03_00009", "Flushed Away - Coin Behind Central Drain Skeleton Shacks Near Exit Pipe #4" },
            { "8_03_00010", "Flushed Away - Coin Behind Central Drain Skeleton Shacks Near Exit Pipe #5" },
            { "8_03_00011", "Flushed Away - Coin Behind Central Drain Skeleton Shacks Near Exit Pipe #6" },
            { "8_03_00012", "Flushed Away - Coin Behind Central Drain Skeleton Shacks Near Exit Pipe #7" },
            { "8_03_00013", "Flushed Away - Coin Behind Central Drain Skeleton Shacks Near Exit Pipe #8" },
            { "8_03_00033", "Flushed Away - Coin on Central Drain Skeleton Shack Near Exit Pipe #1" },
            { "8_03_00036", "Flushed Away - Coin on Central Drain Skeleton Shack Near Exit Pipe #2" },
            { "8_03_00034", "Flushed Away - Coin on Central Drain Skeleton Shack Near Exit Pipe #3" },
            { "8_03_00032", "Flushed Away - Coin on Central Drain Skeleton Shack Near Exit Pipe #4" },
            { "8_03_00035", "Flushed Away - Coin on Central Drain Skeleton Shack Near Exit Pipe #5" },
            { "8_03_00038", "Flushed Away - Coin on Central Drain Skeleton Shack Near Exit Pipe #6" },
            { "8_03_00042", "Flushed Away - Coin on Central Drain Skeleton Shack Near Exit Pipe #7" },
            { "8_03_00039", "Flushed Away - Coin on Central Drain Skeleton Shack Near Exit Pipe #8" },
            { "8_03_00037", "Flushed Away - Coin on Central Drain Skeleton Shack Near Exit Pipe #9" },
            { "8_03_00040", "Flushed Away - Coin on Central Drain Skeleton Shack Near Exit Pipe #10" },
            { "8_03_00044", "Flushed Away - Coin on Central Drain Skeleton Shack Near Exit Pipe #11" },
            { "8_03_00047", "Flushed Away - Coin on Central Drain Skeleton Shack Near Exit Pipe #12" },
            { "8_03_00045", "Flushed Away - Coin on Central Drain Skeleton Shack Near Exit Pipe #13" },
            { "8_03_00043", "Flushed Away - Coin on Central Drain Skeleton Shack Near Exit Pipe #14" },
            { "8_03_00046", "Flushed Away - Coin on Central Drain Skeleton Shack Near Exit Pipe #15" },
            { "8_03_00014", "Flushed Away - Coin in Ring Around Timer in Central Drain #1" },
            { "8_03_00017", "Flushed Away - Coin in Ring Around Timer in Central Drain #2" },
            { "8_03_00020", "Flushed Away - Coin in Ring Around Timer in Central Drain #3" },
            { "8_03_00015", "Flushed Away - Coin in Ring Around Timer in Central Drain #4" },
            { "8_03_00021", "Flushed Away - Coin in Ring Around Timer in Central Drain #5" },
            { "8_03_00016", "Flushed Away - Coin in Ring Around Timer in Central Drain #6" },
            { "8_03_00019", "Flushed Away - Coin in Ring Around Timer in Central Drain #7" },
            { "8_03_00022", "Flushed Away - Coin in Ring Around Timer in Central Drain #8" },
            { "8_21_00005", "Flushed Away - Cheese Near Central Drain Exit Pipe" },
            { "8_21_00002", "Flushed Away - Cheese in Central Drain Sewage" },
            // Can be obtained moveless in X1 by accelerating off the ramp
            { "8_03_00041", "Flushed Away - Coin on Central Drain Skeleton Shack Between Shops" },
        };

        [Description("Flushed Away - Central Drain Archway")]
        public static Dictionary<string, string> FlushedAwayCentralDrainArchway = new()
        {
            { string.Empty, nameof(FlushedAwayCentralDrainArchway) + " - !PLACEHOLDER!" }
        };

        [Description("Flushed Away - Central Drain Archway Accessible")]
        public static Dictionary<string, string> FlushedAwayCentralDrainArchwayAccessible = new()
        {
            { "8_03_00049", "Flushed Away - Coin on Central Drain Skeleton Shack Stairway" }
        };

        [Description("Flushed Away - Central Drain Waterfall Accessible")]
        public static Dictionary<string, string> FlushedAwayCentralDrainWaterfallAccessible = new()
        {
            { "8_03_00098", "Flushed Away - Coin Bag on Central Drain Shop Near Waterfall" },
            { "8_03_00052", "Flushed Away - Coin Bag on Central Drain Lemonade Stand Near Waterfall" },
            { "8_03_00053", "Flushed Away - Coin on Central Drain Lemonade Stand Near Waterfall #1" },
            { "8_03_00054", "Flushed Away - Coin on Central Drain Lemonade Stand Near Waterfall #2" },
            { "8_03_00055", "Flushed Away - Coin on Central Drain Lemonade Stand Near Waterfall #3" },
            { "8_03_00056", "Flushed Away - Coin on Central Drain Lemonade Stand Near Waterfall #4" },
            { "8_03_00057", "Flushed Away - Coin on Central Drain Lemonade Stand Near Waterfall #5" },
        };

        [Description("Flushed Away - Central Drain Waterfall and Archway Accessible")]
        public static Dictionary<string, string> FlushedAwayCentralDrainWaterfallAndArchwayAccessible = new()
        {
            { "8_03_00048", "Flushed Away - Coin on Central Drain Skeleton Shack Between Waterfalls #1" },
            { "8_03_00050", "Flushed Away - Coin on Central Drain Skeleton Shack Between Waterfalls #2" },
        };

        [Description("Flushed Away - Central Drain Bunny")]
        public static Dictionary<string, string> FlushedAwayCentralDrainBunny = new()
        {
            { "8_02_00002", "Flushed Away - Bunny - In Central Drain" },
        };

        [Description("Flushed Away - Central Drain High Ground")]
        public static Dictionary<string, string> FlushedAwayCentralDrainHighGround = new()
        {
            { "8_03_00058", "Flushed Away - Coin Bag on Central Drain Lemonade Stand Stairway" },
            { "8_03_00100", "Flushed Away - Chest on Central Drain Shop Stairway" },
            { "8_03_00097", "Flushed Away - Coin on Central Drain Shop Near Ramp Room Exit #1" },
            { "8_03_00096", "Flushed Away - Coin on Central Drain Shop Near Ramp Room Exit #2" },
            { "8_03_00095", "Flushed Away - Coin on Central Drain Shop Near Ramp Room Exit #3" },
            { "8_03_00094", "Flushed Away - Coin on Central Drain Shop Near Ramp Room Exit #4" },
            { "8_03_00093", "Flushed Away - Coin on Central Drain Shop Near Ramp Room Exit #5" },
            { "8_03_00092", "Flushed Away - Coin on Central Drain Shop Near Exit Pipe #1" },
            { "8_03_00091", "Flushed Away - Coin on Central Drain Shop Near Exit Pipe #2" },
            { "8_03_00090", "Flushed Away - Coin Bag on Central Drain Shop Near Exit Pipe" },
            { "8_03_00089", "Flushed Away - Coin on Central Drain Shop Near Exit Pipe #3" },
            { "8_03_00088", "Flushed Away - Coin on Central Drain Shop Near Exit Pipe #4" },
            { "8_03_00087", "Flushed Away - Coin Bag on Central Drain Exit Pipe #1" },
            { "8_03_00086", "Flushed Away - Coin Bag on Central Drain Exit Pipe #2" },
        };

        [Description("Flushed Away - Above Central Drain")]
        public static Dictionary<string, string> FlushedAwayAboveCentralDrain = new()
        {
            { "8_01_00006", "Flushed Away - Gear - Above Central Drain" }
        };


        [Description("Flushed Away - Hidden Coins")]
        public static Dictionary<string, string> FlushedAwayHiddenCoins = new()
        {
            { "8_03_00272", "Flushed Away - Coin Underneath Sewage Leading to Skeletrone Dance Party #1" },
            { "8_03_00271", "Flushed Away - Coin Underneath Sewage Leading to Skeletrone Dance Party #2" },
            { "8_03_00255", "Flushed Away - Coin Underneath Sewage Leading to Skeletrone Dance Party #3" },
            { "8_03_00237", "Flushed Away - Coin Underneath Sewage Leading to Skeletrone Dance Party #4" },
            { "8_03_00236", "Flushed Away - Coin Underneath Sewage Leading to Skeletrone Dance Party #5" },
        };


        [Description("Flushed Away - Out-of-Bounds (EXPERTS ONLY)")]
        public static Dictionary<string, string> FlushedAwayOutOfBounds = new()
        {
            { "8_03_00110", "Flushed Away - Coin Far Out-of-Bounds Near Ramps" },
        };

        public static Dictionary<string, string> FlushedAwaySpecialRules = new()
        {
            { "Flushed Away - Coin on Central Drain Skeleton Shack Between Shops", "X1/B1/J1" },
            { "Flushed Away - Bunny - Above the Sewer Creatures", "X1/B1/J1" },
            { "Flushed Away - Chest on Roof Near Checkpoint", "X1/J1" },
            { "Flushed Away - Coin Bag on Roof Near Checkpoint", "X1/J1" },
            { "Flushed Away - Bunny - Behind Waterfall", "X1/B1/J1" },
            { "Flushed Away - Gear - Skeletrone Dance Party", "X1+B1 | X3/J1" },
            { "Bone Fish Hat", "X1/J1" },
            { "Flushed Away - Chest on Pipe in Alligator Room", "X2/J1 | X1+B2" }
        };

        #endregion

        #region Maurizio's City

        [Description("Maurizio's City - Starting Area")]
        public static Dictionary<string, string> MauriziosCityStartingArea = new()
        {
            { "9_01_00016", "Maurizio's City - Gear - Fare from Umarell on Lowest Level"  },
            { "9_21_00006", "Maurizio's City - Cheese Under Cliff Near Vladeroni on Lowest Level" },
            { "9_09_00058", "Maurizio's City - Checkpoint in Plaza on Lowest Level" },
            { "9_03_00016", "Maurizio's City - Coin on Main Road on Lowest Level #1" },
            { "9_03_00015", "Maurizio's City - Coin on Main Road on Lowest Level #2" },
            { "9_03_00014", "Maurizio's City - Coin on Main Road on Lowest Level #3" },
            { "9_03_00013", "Maurizio's City - Coin on Main Road on Lowest Level #4" },
            { "9_03_00012", "Maurizio's City - Coin on Main Road on Lowest Level #5" },
            { "9_01_00014", "Maurizio's City - Gear - Fare from Shaboiardo" },
            { "9_01_00012", "Maurizio's City - Gear - Fare from Busy Man on Lowest Level" },
            { "9_03_00020", "Maurizio's City - Coin in Building Alcove on Lowest Level #1" },
            { "9_03_00021", "Maurizio's City - Coin in Building Alcove on Lowest Level #2" },
            { "9_03_00022", "Maurizio's City - Coin in Building Alcove on Lowest Level #3" },
            { "9_03_00025", "Maurizio's City - Coin in Building Alcove on Lowest Level #4" },
            { "9_03_00024", "Maurizio's City - Coin in Building Alcove on Lowest Level #5" },
            { "9_03_00023", "Maurizio's City - Coin in Building Alcove on Lowest Level #6" },
            { "9_03_00026", "Maurizio's City - Coin in Building Alcove on Lowest Level #7" },
            { "9_03_00027", "Maurizio's City - Coin in Building Alcove on Lowest Level #8" },
            { "9_03_00028", "Maurizio's City - Coin in Building Alcove on Lowest Level #9" },
            { "9_03_00038", "Maurizio's City - Coin on House Roof in Building Alcove on Lowest Level #1" },
            { "9_03_00039", "Maurizio's City - Coin on House Roof in Building Alcove on Lowest Level #2" },
            { "9_21_00005", "Maurizio's City - Cheese in Building Alcove on Lowest Level" },
            { "9_21_00002", "Maurizio's City - Cheese Near World's Edge on Lowest Level" },
            { "9_03_00017", "Maurizio's City - Coin on Main Road Ramp from Lowest Level #1" },
            { "9_03_00018", "Maurizio's City - Coin on Main Road Ramp from Lowest Level #2" },
            { "9_03_00019", "Maurizio's City - Coin on Main Road Ramp from Lowest Level #3" },
            { "9_03_00029", "Maurizio's City - Coin on Main Road Ramp from Lowest Level #4" },
            { "9_03_00030", "Maurizio's City - Coin on Main Road Ramp from Lowest Level #5" },
            { "9_03_00031", "Maurizio's City - Coin on Main Road Ramp from Lowest Level #6" },
            { "9_03_00032", "Maurizio's City - Coin on Main Road Ramp from Lowest Level #7" },
            { "9_03_00036", "Maurizio's City - Coin Left of Main Road Ramp from Lowest Level" },
            { "9_03_00035", "Maurizio's City - Coin Right of Main Road Ramp from Lowest Level" },
            { "9_03_00037", "Maurizio's City - Coin on Main Road Ramp from Lowest Level #8" },
            { "9_03_00041", "Maurizio's City - Coin on Main Road Ramp from Lowest Level #9" },
            { "9_03_00043", "Maurizio's City - Coin on Main Road Ramp from Lowest Level #10" },
            { "9_03_00044", "Maurizio's City - Coin on Main Road Ramp from Lowest Level #11" },
            { "9_03_00047", "Maurizio's City - Coin on Main Road Ramp from Lowest Level #12" },
            { "9_03_00049", "Maurizio's City - Coin Near Hydrant Left of Main Road Ramp from Lowest Level #1" },
            { "9_03_00048", "Maurizio's City - Coin Near Hydrant Left of Main Road Ramp from Lowest Level #2" },
            { "9_03_00057", "Maurizio's City - Coin on Roof Left of Main Road Ramp from Lowest Level #1" },
            { "9_03_00056", "Maurizio's City - Coin on Roof Left of Main Road Ramp from Lowest Level #2" },
            { "9_03_00055", "Maurizio's City - Coin Bag on Roof Left of Main Road Ramp from Lowest Level" },
            { "9_03_00152", "Maurizio's City - Coin on Left Tree on Lower Middle Level #1" },
            { "9_03_00156", "Maurizio's City - Coin on Left Tree on Lower Middle Level #2" },
            { "9_03_00155", "Maurizio's City - Coin Bag on Left Tree on Lower Middle Level" },
            { "9_03_00154", "Maurizio's City - Coin on Left Tree on Lower Middle Level #3" },
            { "9_03_00160", "Maurizio's City - Coin on Left Tree on Lower Middle Level #4" },
            { "9_03_00153", "Maurizio's City - Coin on Right Tree on Lower Middle Level #1" },
            { "9_03_00159", "Maurizio's City - Coin on Right Tree on Lower Middle Level #2" },
            { "9_03_00158", "Maurizio's City - Coin Bag on Right Tree on Lower Middle Level" },
            { "9_03_00157", "Maurizio's City - Coin on Right Tree on Lower Middle Level #3" },
            { "9_03_00161", "Maurizio's City - Coin on Right Tree on Lower Middle Level #4" },
            { "9_03_00058", "Maurizio's City - Coin on Main Road on Lower Middle Level #1" },
            { "9_03_00059", "Maurizio's City - Coin on Main Road on Lower Middle Level #2" },
            { "9_03_00060", "Maurizio's City - Coin on Main Road on Lower Middle Level #3" },
            { "9_03_00061", "Maurizio's City - Coin on Main Road on Lower Middle Level #4" },
            { "9_03_00062", "Maurizio's City - Coin on Main Road on Lower Middle Level #5" },
            { "9_03_00063", "Maurizio's City - Coin on Main Road on Lower Middle Level #6" },
            { "9_03_00064", "Maurizio's City - Coin on Main Road on Lower Middle Level #7" },
            { "9_03_00104", "Maurizio's City - Coin on House Roof on Lower Middle Level #1" },
            { "9_03_00105", "Maurizio's City - Coin on House Roof on Lower Middle Level #2" },
            { "9_03_00106", "Maurizio's City - Coin on House Roof on Lower Middle Level #3" },
            { "9_03_00108", "Maurizio's City - Coin on House Roof on Lower Middle Level #4" },
            { "9_03_00109", "Maurizio's City - Coin on House Roof on Lower Middle Level #5" },
            { "9_03_00110", "Maurizio's City - Coin on House Roof on Lower Middle Level #6" },
            { "9_01_00007", "Maurizio's City - Gear - Fare from Busy Man on Lower Middle Level" },
            { "9_21_00003", "Maurizio's City - Cheese Near Oil Pump on Lower Middle Level" },
            { "9_03_00140", "Maurizio's City - Coin on Ledge Left of Main Road Ramp Between Middle Levels #1" },
            { "9_03_00141", "Maurizio's City - Coin on Ledge Left of Main Road Ramp Between Middle Levels #2" },
            { "9_03_00142", "Maurizio's City - Coin on Ledge Left of Main Road Ramp Between Middle Levels #3" },
            { "9_03_00143", "Maurizio's City - Coin on Ledge Left of Main Road Ramp Between Middle Levels #4" },
            { "9_03_00144", "Maurizio's City - Coin on Ledge Left of Main Road Ramp Between Middle Levels #5" },
            { "9_03_00145", "Maurizio's City - Coin on Ledge Left of Main Road Ramp Between Middle Levels #6" },
            { "9_03_00146", "Maurizio's City - Chest on Ledge Left of Main Road Ramp Between Middle Levels" },
            { "9_03_00139", "Maurizio's City - Coin on Ledge Right of Main Road Ramp Between Middle Levels #1" },
            { "9_03_00138", "Maurizio's City - Coin on Ledge Right of Main Road Ramp Between Middle Levels #2" },
            { "9_03_00137", "Maurizio's City - Coin on Ledge Right of Main Road Ramp Between Middle Levels #3" },
            { "9_03_00136", "Maurizio's City - Coin on Ledge Right of Main Road Ramp Between Middle Levels #4" },
            { "9_03_00210", "Maurizio's City - Coin on Main Road on Upper Middle Level Before Checkpoint #1" },
            { "9_03_00211", "Maurizio's City - Coin on Main Road on Upper Middle Level Before Checkpoint #2" },
            { "9_03_00212", "Maurizio's City - Coin on Main Road on Upper Middle Level Before Checkpoint #3" },
            { "9_03_00213", "Maurizio's City - Coin on Main Road on Upper Middle Level Before Checkpoint #4" },
            { "9_09_00365", "Maurizio's City - Checkpoint on Upper Middle Level" },
            { "9_03_00232", "Maurizio's City - Coin on Main Road on Upper Middle Level After Checkpoint #1" },
            { "9_03_00231", "Maurizio's City - Coin on Main Road on Upper Middle Level After Checkpoint #2" },
            { "9_03_00230", "Maurizio's City - Coin on Main Road on Upper Middle Level After Checkpoint #3" },
            { "9_03_00229", "Maurizio's City - Coin on Main Road on Upper Middle Level After Checkpoint #4" },
            { "9_03_00228", "Maurizio's City - Coin on Main Road on Upper Middle Level After Checkpoint #5" },
            { "9_21_00008", "Maurizio's City - Cheese in Passageway Under Metavoidal Poster" },
            { "9_21_00007", "Maurizio's City - Cheese in Cheese Shop on Upper Middle Level #1" },
            { "9_21_00004", "Maurizio's City - Cheese in Cheese Shop on Upper Middle Level #2" },
            { "9_03_00199", "Maurizio's City - Coin on Cliff Off of Upper Middle Level #1" },
            { "9_03_00198", "Maurizio's City - Coin on Cliff Off of Upper Middle Level #2" },
            { "9_03_00197", "Maurizio's City - Coin on Cliff Off of Upper Middle Level #3" },
            { "9_03_00151", "Maurizio's City - Coin on Cliff Off of Upper Middle Level #4" },
            { "9_03_00150", "Maurizio's City - Coin on Cliff Off of Upper Middle Level #5" },
            { "9_03_00149", "Maurizio's City - Coin on Cliff Off of Upper Middle Level #6" },
            { "9_03_00148", "Maurizio's City - Coin on Cliff Off of Upper Middle Level #7" },
            { "9_03_00147", "Maurizio's City - Coin on Cliff Off of Upper Middle Level #8" },
            { "9_03_00124", "Maurizio's City - Coin on Cliff Off of Upper Middle Level #9" },
            { "9_03_00123", "Maurizio's City - Safe on Cliff Off of Upper Middle Level" },
            { "9_03_00122", "Maurizio's City - Coin on Cliff Off of Upper Middle Level #10" },
            { "9_03_00258", "Maurizio's City - Coin on Main Road Near Pizza Restaurants on Upper Middle Level #1" },
            { "9_03_00257", "Maurizio's City - Coin on Main Road Near Pizza Restaurants on Upper Middle Level #2" },
            { "9_03_00256", "Maurizio's City - Coin on Main Road Near Pizza Restaurants on Upper Middle Level #3" },
            { "9_03_00255", "Maurizio's City - Coin on Main Road Near Pizza Restaurants on Upper Middle Level #4" },
            { "9_03_00254", "Maurizio's City - Coin on Main Road Near Pizza Restaurants on Upper Middle Level #5" },
            { "9_03_00215", "Maurizio's City - Coin in Construction Site on Upper Middle Level #1" },
            { "9_03_00221", "Maurizio's City - Coin in Construction Site on Upper Middle Level #2" },
            { "9_03_00234", "Maurizio's City - Coin in Construction Site on Upper Middle Level #3" },
            { "9_03_00240", "Maurizio's City - Coin in Construction Site on Upper Middle Level #4" },
            { "9_03_00246", "Maurizio's City - Coin in Construction Site on Upper Middle Level #5" },
            { "9_03_00250", "Maurizio's City - Coin in Construction Site on Upper Middle Level #6" },
            { "9_03_00216", "Maurizio's City - Coin in Construction Site on Upper Middle Level #7" },
            { "9_03_00222", "Maurizio's City - Coin Bag in Construction Site on Upper Middle Level #1" },
            { "9_03_00235", "Maurizio's City - Coin in Construction Site on Upper Middle Level #8" },
            { "9_03_00241", "Maurizio's City - Coin in Construction Site on Upper Middle Level #9" },
            { "9_03_00247", "Maurizio's City - Coin Bag in Construction Site on Upper Middle Level #2" },
            { "9_03_00251", "Maurizio's City - Coin in Construction Site on Upper Middle Level #10" },
            { "9_03_00217", "Maurizio's City - Coin in Construction Site on Upper Middle Level #11" },
            { "9_03_00223", "Maurizio's City - Coin in Construction Site on Upper Middle Level #12" },
            { "9_03_00236", "Maurizio's City - Coin in Construction Site on Upper Middle Level #13" },
            { "9_03_00242", "Maurizio's City - Coin in Construction Site on Upper Middle Level #14" },
            { "9_03_00248", "Maurizio's City - Coin in Construction Site on Upper Middle Level #15" },
            { "9_03_00252", "Maurizio's City - Coin in Construction Site on Upper Middle Level #16" },
            { "9_03_00218", "Maurizio's City - Coin in Construction Site on Upper Middle Level #17" },
            { "9_03_00224", "Maurizio's City - Coin in Construction Site on Upper Middle Level #18" },
            { "9_03_00237", "Maurizio's City - Coin in Construction Site on Upper Middle Level #19" },
            { "9_03_00243", "Maurizio's City - Coin Bag in Construction Site on Upper Middle Level #3" },
            { "9_03_00249", "Maurizio's City - Coin in Construction Site on Upper Middle Level #20" },
            { "9_03_00219", "Maurizio's City - Coin in Construction Site on Upper Middle Level #21" },
            { "9_03_00238", "Maurizio's City - Coin in Construction Site on Upper Middle Level #22" },
            { "9_03_00244", "Maurizio's City - Coin in Construction Site on Upper Middle Level #23" },
            { "9_03_00220", "Maurizio's City - Coin in Construction Site on Upper Middle Level #24" },
            { "9_03_00226", "Maurizio's City - Coin in Construction Site on Upper Middle Level #25" },
            { "9_03_00239", "Maurizio's City - Coin in Construction Site on Upper Middle Level #26" },
            { "9_03_00245", "Maurizio's City - Coin in Construction Site on Upper Middle Level #27" },
            { "9_21_00000", "Maurizio's City - Cheese in Construction Site on Upper Middle Level" },
            { "9_03_00302", "Maurizio's City - Coin on Main Road Ramp to Upper Level #1" },
            { "9_03_00326", "Maurizio's City - Coin on Main Road Ramp to Upper Level #2" },
            { "9_03_00327", "Maurizio's City - Coin on Main Road Ramp to Upper Level #3" },
            { "9_03_00328", "Maurizio's City - Coin on Main Road Ramp to Upper Level #4" },
            { "9_03_00330", "Maurizio's City - Coin on Main Road Ramp to Upper Level #5" },
            { "9_03_00331", "Maurizio's City - Coin on Main Road on Upper Level #1" },
            { "9_03_00332", "Maurizio's City - Coin on Main Road on Upper Level #2" },
            { "9_03_00333", "Maurizio's City - Coin on Main Road on Upper Level #3" },
            { "9_03_00334", "Maurizio's City - Coin on Main Road on Upper Level #4" },
            { "9_03_00335", "Maurizio's City - Coin on Main Road on Upper Level #5" },
            { "9_03_00342", "Maurizio's City - Coin Leading Up Building on Upper Level #1" },
            { "9_03_00343", "Maurizio's City - Coin Leading Up Building on Upper Level #2" },
            { "9_03_00348", "Maurizio's City - Coin Leading Up Building on Upper Level #3" },
            { "9_03_00349", "Maurizio's City - Coin Leading Up Building on Upper Level #4" },
            { "9_03_00352", "Maurizio's City - Coin Leading Up Building on Upper Level #5" },
            { "9_03_00355", "Maurizio's City - Coin Leading Up Building on Upper Level #6" },
            { "9_01_00009", "Maurizio's City - Gear - Fare from Pietro Parcheggio" },
            { "9_01_00017", "Maurizio's City - Gear - Fare from Uigliam" },
            { "9_01_00008", "Maurizio's City - Gear - Fare from Doggo" },
            { "9_21_00001", "Maurizio's City - Cheese Near Doggo on Upper Level" },
        };

        [Description("Maurizio's City - Oil Pumps")]
        public static Dictionary<string, string> MauriziosCitySpin = new()
        {
            { "9_01_00002", "Maurizio's City - Gear - Oil Pump on Lowest Level" },
            { "9_01_00001", "Maurizio's City - Gear - Oil Pump on Lower Middle Level" },
            { "9_01_00003", "Maurizio's City - Gear - Oil Pump on Higher Middle Level" },
            { "9_01_00000", "Maurizio's City - Gear - Oil Pump on Highest Level" },
        };

        [Description("Maurizio's City - Expert 2")]
        public static Dictionary<string, string> MauriziosCityExpert2 = new()
        {
            { "9_03_00116", "Maurizio's City - Coin on Red Beams on Lower Middle Level #1" },
            { "9_03_00118", "Maurizio's City - Coin on Red Beams on Lower Middle Level #2" },
            { "9_03_00119", "Maurizio's City - Coin on Red Beams on Lower Middle Level #3" },
            { "9_03_00121", "Maurizio's City - Coin on Red Beams on Lower Middle Level #4" },
            { "9_03_00294", "Maurizio's City - Coin Bag on Gimmy's Roof" },
        };

        [Description("Maurizio's City - Lower High Ground")]
        public static Dictionary<string, string> MauriziosCityLowerHighGround = new()
        {
            { "9_03_00113", "Maurizio's City - Coin on Red Beams on Lower Middle Level #5" },
            { "9_03_00101", "Maurizio's City - Coin on Red Beams on Lower Middle Level #6" },
            { "9_03_00114", "Maurizio's City - Coin on Red Beams on Lower Middle Level #7" },
            { "9_03_00102", "Maurizio's City - Coin on Red Beams on Lower Middle Level #8" },
            { "9_03_00115", "Maurizio's City - Coin on Red Beams on Lower Middle Level #9" },
            { "9_03_00103", "Maurizio's City - Coin on Red Beams on Lower Middle Level #10" },
            { "9_03_00095", "Maurizio's City - Coin on Red Beams on Lower Middle Level #11" },
            { "9_03_00097", "Maurizio's City - Coin on Red Beams on Lower Middle Level #12" },
            { "9_03_00098", "Maurizio's City - Coin on Red Beams on Lower Middle Level #13" },
            { "9_03_00100", "Maurizio's City - Coin on Red Beams on Lower Middle Level #14" },
            { "9_03_00050", "Maurizio's City - Safe on Tree Near Start" },
            { "9_09_00165", "Maurizio's City - Checkpoint on Building on Lowest Level" },
            { "9_03_00192", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #1" },
            { "9_03_00193", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #2" },
            { "9_03_00195", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #3" },
            { "9_03_00196", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #4" },
            { "9_03_00191", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #5" },
            { "9_03_00189", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #6" },
            { "9_03_00187", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #7" },
            { "9_03_00185", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #8" },
            { "9_03_00179", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #9" },
            { "9_03_00172", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #10" },
            { "9_03_00171", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #11" },
            { "9_03_00169", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #12" },
            { "9_03_00168", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #13" },
            { "9_03_00178", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #14" },
            { "9_03_00184", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #15" },
            { "9_03_00186", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #16" },
            { "9_03_00188", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #17" },
            { "9_03_00190", "Maurizio's City - Coin Surrounding Skylight on Building Above Lowest Level Plaza #18" },
            { "9_03_00134", "Maurizio's City - Coin Surrounding Timer on Building Above Lowest Level Plaza #1" },
            { "9_03_00131", "Maurizio's City - Coin Surrounding Timer on Building Above Lowest Level Plaza #2" },
            { "9_03_00128", "Maurizio's City - Coin Surrounding Timer on Building Above Lowest Level Plaza #3" },
            { "9_03_00133", "Maurizio's City - Coin Surrounding Timer on Building Above Lowest Level Plaza #4" },
            { "9_03_00127", "Maurizio's City - Coin Surrounding Timer on Building Above Lowest Level Plaza #5" },
            { "9_03_00132", "Maurizio's City - Coin Surrounding Timer on Building Above Lowest Level Plaza #6" },
            { "9_03_00129", "Maurizio's City - Coin Surrounding Timer on Building Above Lowest Level Plaza #7" },
            { "9_03_00126", "Maurizio's City - Coin Surrounding Timer on Building Above Lowest Level Plaza #8" },
            { "9_03_00092", "Maurizio's City - Coin Near Skylight on Building Near Purple Tunnel Entrance #1" },
            { "9_03_00094", "Maurizio's City - Coin Near Skylight on Building Near Purple Tunnel Entrance #2" },
            { "9_03_00085", "Maurizio's City - Coin Near Skylight on Building Near Purple Tunnel Entrance #3" },
            { "9_03_00087", "Maurizio's City - Coin Near Skylight on Building Near Purple Tunnel Entrance #4" },
            { "9_03_00164", "Maurizio's City - Coin on Alcove Building Above Lowest Level Plaza #1" },
            { "9_03_00180", "Maurizio's City - Coin on Alcove Building Above Lowest Level Plaza #2" },
            { "9_03_00165", "Maurizio's City - Coin on Alcove Building Above Lowest Level Plaza #3" },
            { "9_03_00181", "Maurizio's City - Coin on Alcove Building Above Lowest Level Plaza #4" },
            { "9_03_00166", "Maurizio's City - Coin on Alcove Building Above Lowest Level Plaza #5" },
            { "9_03_00182", "Maurizio's City - Coin on Alcove Building Above Lowest Level Plaza #6" },
            { "9_03_00167", "Maurizio's City - Coin on Alcove Building Above Lowest Level Plaza #7" },
            { "9_03_00183", "Maurizio's City - Coin on Alcove Building Above Lowest Level Plaza #8" },
            { "9_03_00201", "Maurizio's City - Coin on Brown Building on Lower Middle Level #1" },
            { "9_03_00202", "Maurizio's City - Coin on Brown Building on Lower Middle Level #2" },
            { "9_03_00203", "Maurizio's City - Coin on Brown Building on Lower Middle Level #3" },
            { "9_03_00206", "Maurizio's City - Coin on Dark Gray Building on Lower Middle Level #1" },
            { "9_03_00207", "Maurizio's City - Coin Bag on Dark Gray Building on Lower Middle Level #1" },
            { "9_03_00208", "Maurizio's City - Coin Bag on Dark Gray Building on Lower Middle Level #2" },
            { "9_03_00209", "Maurizio's City - Coin on Dark Gray Building on Lower Middle Level #2" },
            { "9_03_00296", "Maurizio's City - Coin on Tonino's Pizza #1" },
            { "9_03_00297", "Maurizio's City - Coin on Tonino's Pizza #2" },
            { "9_03_00298", "Maurizio's City - Coin on Morco's Pizza #1" },
            { "9_03_00299", "Maurizio's City - Coin on Morco's Pizza #2" },
            { "9_03_00347", "Maurizio's City - Chest in Red Beam Structure Overlooking Cliff on Upper Middle Level" }
        };

        [Description("Maurizio's City - Coin Bags on Roofs Under Maurizio's Building")]
        public static Dictionary<string, string> MauriziosCityRoofsUnderMaurizio = new()
        {
            { "9_03_00301", "Maurizio's City - Coin Bag on Mario's Pizza Roof Near Maurizio's Building" },
            { "9_03_00346", "Maurizio's City - Coin Bag on Hotel Roof Near Maurizio's Building" }
        };

        [Description("Maurizio's City - Trickier High Ground")]
        public static Dictionary<string, string> MauriziosCityTrickierHighGround = new()
        {
            { "9_01_00010", "Maurizio's City - Gear - On Water Tower Near Hat World" },
            { "9_01_00006", "Maurizio's City - Gear - On Maurizio's Statue" },
            { "9_03_00325", "Maurizio's City - Coin Bag on Tree Behind Brown Buildings on Upper Middle Level #1" },
            { "9_03_00344", "Maurizio's City - Coin Bag on Tree Behind Brown Buildings on Upper Middle Level #2" },
            { "9_03_00375", "Maurizio's City - Coin Between Skylights on Brown Building Near Maurizio's #1" },
            { "9_03_00374", "Maurizio's City - Coin Between Skylights on Brown Building Near Maurizio's #2" },
            { "9_03_00373", "Maurizio's City - Coin Between Skylights on Brown Building Near Maurizio's #3" },
            { "9_03_00378", "Maurizio's City - Coin Between Skylights on Brown Building Near Maurizio's #4" },
            { "9_03_00376", "Maurizio's City - Coin Between Skylights on Brown Building Near Maurizio's #5" },
            { "9_03_00381", "Maurizio's City - Coin Between Skylights on Brown Building Near Maurizio's #6" },
            { "9_03_00380", "Maurizio's City - Coin Between Skylights on Brown Building Near Maurizio's #7" },
            { "9_03_00379", "Maurizio's City - Coin Between Skylights on Brown Building Near Maurizio's #8" },
            { "9_03_00394", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #1" },
            { "9_03_00393", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #2" },
            { "9_03_00392", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #3" },
            { "9_03_00391", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #4" },
            { "9_03_00390", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #5" },
            { "9_03_00395", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #6" },
            { "9_03_00397", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #7" },
            { "9_03_00399", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #8" },
            { "9_03_00401", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #9" },
            { "9_03_00403", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #10" },
            { "9_03_00405", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #11" },
            { "9_03_00406", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #12" },
            { "9_03_00407", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #13" },
            { "9_03_00408", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #14" },
            { "9_03_00409", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #15" },
            { "9_03_00404", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #16" },
            { "9_03_00402", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #17" },
            { "9_03_00400", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #18" },
            { "9_03_00398", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #19" },
            { "9_03_00396", "Maurizio's City - Coin Surrounding Skylight on Tall Dark Gray Building Near Maurizio's #20" },
            { "9_01_00013", "Maurizio's City - Gear - In Large Red Beam Structure" },
            { "9_03_00443", "Maurizio's City - Coin in Arrow Above Red Beam #1" },
            { "9_03_00441", "Maurizio's City - Coin in Arrow Above Red Beam #2" },
            { "9_03_00410", "Maurizio's City - Coin in Arrow Above Red Beam #3" },
            { "9_03_00411", "Maurizio's City - Coin in Arrow Above Red Beam #4" },
            { "9_03_00412", "Maurizio's City - Coin in Arrow Above Red Beam #5" },
            { "9_03_00388", "Maurizio's City - Coin in Arrow Above Red Beam #6" },
            { "9_03_00389", "Maurizio's City - Coin in Arrow Above Red Beam #7" },
            { "9_03_00386", "Maurizio's City - Coin in Arrow Above Red Beam #8" },
            { "9_03_00414", "Maurizio's City - Coin Bag on Brown Building Near Large Red Beam Structure #1" },
            { "9_03_00413", "Maurizio's City - Coin Bag on Brown Building Near Large Red Beam Structure #2" },
            { "9_01_00015", "Maurizio's City - Gear - On Brown Building Near Large Red Beam Structure" },
            { "9_03_00452", "Maurizio's City - Coin on Top of Large Red Beam Structure #1" },
            { "9_03_00453", "Maurizio's City - Coin on Top of Large Red Beam Structure #2" },
            { "9_03_00454", "Maurizio's City - Coin on Top of Large Red Beam Structure #3" },
            { "9_03_00455", "Maurizio's City - Coin on Top of Large Red Beam Structure #4" },
        };

        [Description("Maurizio's City - Maurizio's Building Lower Ledge")]
        public static Dictionary<string, string> MauriziosCityMaurizioBuildingLower = new()
        {
            { "9_09_00390", "Maurizio's City - Checkpoint on Maurizio's Building Lower Ledge" },
            { "9_03_00420", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #1" },
            { "9_03_00421", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #2" },
            { "9_03_00422", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #3" },
            { "9_03_00423", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #4" },
            { "9_03_00425", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #5" },
            { "9_03_00426", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #6" },
            { "9_03_00427", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #7" },
            { "9_03_00428", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #8" },
            { "9_03_00429", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #9" },
            { "9_03_00430", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #10" },
            { "9_03_00431", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #11" },
            { "9_03_00432", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #12" },
            { "9_03_00433", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #13" },
            { "9_03_00434", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #14" },
            { "9_03_00435", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #15" },
            { "9_03_00436", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #16" },
            { "9_03_00437", "Maurizio's City - Coin on Maurizio's Building Lower Ledge #17" },
        };

        [Description("Maurizio's City - Maurizio's Building Maurizio Area")]
        public static Dictionary<string, string> MauriziosCityMaurizioBuildingMiddle = new()
        {
            { "9_01_00004", "Maurizio's City - Gear - Help Maurizio" },
        };

        [Description("Maurizio's City - Maurizio's Building Upper Area")]
        public static Dictionary<string, string> MauriziosCityMaurizioBuildingUpper = new()
        {
            { "9_02_00002", "Maurizio's City - Bunny - On Top of Maurizio's Building" },
            { "9_07_00024", "Purchase Captain Abs-urd Hat" },
            { "9_07_00025", "Purchase Roid-Man Hat" },
        };

        [Description("Maurizio's City - Island Near Hat World")]
        public static Dictionary<string, string> MauriziosCityIslandNearHatWorld = new()
        {
            { "9_03_00077", "Maurizio's City - Coin on Tall Island Near Hat World #1" },
            { "9_03_00084", "Maurizio's City - Coin on Tall Island Near Hat World #2" },
            { "9_03_00076", "Maurizio's City - Coin on Tall Island Near Hat World #3" },
            { "9_03_00070", "Maurizio's City - Coin on Tall Island Near Hat World #4" },
            { "9_03_00083", "Maurizio's City - Coin on Tall Island Near Hat World #5" },
            { "9_03_00075", "Maurizio's City - Coin on Tall Island Near Hat World #6" },
            { "9_03_00069", "Maurizio's City - Coin on Tall Island Near Hat World #7" },
            { "9_03_00082", "Maurizio's City - Coin on Tall Island Near Hat World #8" },
            { "9_03_00074", "Maurizio's City - Coin on Tall Island Near Hat World #9" },
            { "9_03_00068", "Maurizio's City - Coin on Tall Island Near Hat World #10" },
            { "9_03_00081", "Maurizio's City - Coin on Tall Island Near Hat World #11" },
            { "9_03_00067", "Maurizio's City - Coin on Tall Island Near Hat World #12" },
            { "9_03_00091", "Maurizio's City - Coin on Tall Island Near Hat World #13" },
            { "9_03_00089", "Maurizio's City - Coin on Tall Island Near Hat World #14" },
            { "9_01_00018", "Maurizio's City - Gear - On Tall Island Near Hat World" },
            { "9_03_00072", "Maurizio's City - Coin on Tall Island Near Hat World #15" },
            { "9_03_00066", "Maurizio's City - Coin on Tall Island Near Hat World #16" },
            { "9_03_00079", "Maurizio's City - Coin on Tall Island Near Hat World #17" },
            { "9_03_00078", "Maurizio's City - Coin on Tall Island Near Hat World #18" },
        };

        [Description("Maurizio's City - Roofs Under Checkpoint Building")]
        public static Dictionary<string, string> MauriziosCityExpert2RoofsUnderCheckpointBuilding = new()
        {
            { "9_03_00323", "Maurizio's City - Coin on Building Near Van Biodiesel #1" },
            { "9_03_00320", "Maurizio's City - Coin on Building Near Van Biodiesel #2" },
            { "9_03_00317", "Maurizio's City - Coin on Building Near Van Biodiesel #3" },
            { "9_03_00314", "Maurizio's City - Coin on Building Near Van Biodiesel #4" },
            { "9_03_00311", "Maurizio's City - Coin on Building Near Van Biodiesel #5" },
            { "9_03_00308", "Maurizio's City - Coin on Building Near Van Biodiesel #6" },
            { "9_03_00305", "Maurizio's City - Coin on Building Near Van Biodiesel #7" },
            { "9_03_00322", "Maurizio's City - Coin on Building Near Van Biodiesel #8" },
            { "9_03_00319", "Maurizio's City - Coin on Building Near Van Biodiesel #9" },
            { "9_03_00316", "Maurizio's City - Coin Bag on Building Near Van Biodiesel #1" },
            { "9_03_00310", "Maurizio's City - Coin Bag on Building Near Van Biodiesel #2" },
            { "9_03_00307", "Maurizio's City - Coin on Building Near Van Biodiesel #10" },
            { "9_03_00304", "Maurizio's City - Coin on Building Near Van Biodiesel #11" },
            { "9_03_00321", "Maurizio's City - Coin on Building Near Van Biodiesel #12" },
            { "9_03_00318", "Maurizio's City - Coin on Building Near Van Biodiesel #13" },
            { "9_03_00315", "Maurizio's City - Coin on Building Near Van Biodiesel #14" },
            { "9_03_00312", "Maurizio's City - Coin on Building Near Van Biodiesel #15" },
            { "9_03_00309", "Maurizio's City - Coin on Building Near Van Biodiesel #16" },
            { "9_03_00306", "Maurizio's City - Coin on Building Near Van Biodiesel #17" },
            { "9_03_00303", "Maurizio's City - Coin on Building Near Van Biodiesel #18" },
            { "9_03_00341", "Maurizio's City - Coin on Pink House Roof on Upper Level #1" },
            { "9_03_00340", "Maurizio's City - Coin on Pink House Roof on Upper Level #2" },
            { "9_03_00339", "Maurizio's City - Coin on Pink House Roof on Upper Level #3" },
            { "9_03_00338", "Maurizio's City - Coin on Pink House Roof on Upper Level #4" },
            { "9_03_00337", "Maurizio's City - Coin on Pink House Roof on Upper Level #5" },
        };

        [Description("Maurizio's City - Checkpoint Building on Upper Level")]
        public static Dictionary<string, string> MauriziosCityCheckpointBuildingOnUpperLevel = new()
        {
            { "9_03_00357", "Maurizio's City - Coin Leading Up Building on Upper Level #7" },
            { "9_03_00371", "Maurizio's City - Coin Leading Up Building on Upper Level #8" },
            { "9_03_00372", "Maurizio's City - Coin Leading Up Building on Upper Level #9" },
            { "9_09_00345", "Maurizio's City - Checkpoint on Building on Upper Level" },
        };

        [Description("Maurizio's City - Lower Plaza Central Building")]
        public static Dictionary<string, string> MauriziosCityLowerPlazaCenterBuilding = new()
        {
            { "9_03_00275", "Maurizio's City - Coin on Central Building in Lowest Level Plaza #1" },
            { "9_03_00276", "Maurizio's City - Coin on Central Building in Lowest Level Plaza #2" },
            { "9_03_00277", "Maurizio's City - Coin on Central Building in Lowest Level Plaza #3" },
            { "9_03_00272", "Maurizio's City - Coin on Central Building in Lowest Level Plaza #4" },
            { "9_03_00274", "Maurizio's City - Coin on Central Building in Lowest Level Plaza #5" },
            { "9_03_00267", "Maurizio's City - Coin on Central Building in Lowest Level Plaza #6" },
            { "9_03_00268", "Maurizio's City - Coin on Central Building in Lowest Level Plaza #7" },
            { "9_01_00011", "Maurizio's City - Gear - On Central Building in Lowest Level Plaza" },
            { "9_03_00270", "Maurizio's City - Coin on Central Building in Lowest Level Plaza #8" },
            { "9_03_00271", "Maurizio's City - Coin on Central Building in Lowest Level Plaza #9" },
            { "9_03_00264", "Maurizio's City - Coin on Central Building in Lowest Level Plaza #10" },
            { "9_03_00266", "Maurizio's City - Coin on Central Building in Lowest Level Plaza #11" },
            { "9_03_00261", "Maurizio's City - Coin on Central Building in Lowest Level Plaza #12" },
            { "9_03_00262", "Maurizio's City - Coin on Central Building in Lowest Level Plaza #13" },
            { "9_03_00263", "Maurizio's City - Coin on Central Building in Lowest Level Plaza #14" },
        };

        [Description("Maurizio's City - Orange Blocks on Red Beams")]
        public static Dictionary<string, string> MauriziosCityOrangeBlocksOnRedBeams = new()
        {
            { "9_03_00289", "Maurizio's City - Coin Bag on Orange Blocks on Red Beams #1" },
            { "9_03_00290", "Maurizio's City - Coin on Orange Blocks on Red Beams #1" },
            { "9_03_00291", "Maurizio's City - Coin on Orange Blocks on Red Beams #2" },
            { "9_03_00292", "Maurizio's City - Coin on Orange Blocks on Red Beams #3" },
            { "9_03_00293", "Maurizio's City - Coin Bag on Orange Blocks on Red Beams #2" },
            { "9_03_00288", "Maurizio's City - Coin on Orange Blocks on Red Beams #4" },
            { "9_03_00286", "Maurizio's City - Coin on Orange Blocks on Red Beams #5" },
            { "9_03_00284", "Maurizio's City - Coin on Orange Blocks on Red Beams #6" },
            { "9_03_00282", "Maurizio's City - Coin Bag on Orange Blocks on Red Beams #3" },
            { "9_03_00281", "Maurizio's City - Coin on Orange Blocks on Red Beams #7" },
            { "9_03_00280", "Maurizio's City - Coin on Orange Blocks on Red Beams #8" },
            { "9_03_00279", "Maurizio's City - Coin on Orange Blocks on Red Beams #9" },
            { "9_03_00278", "Maurizio's City - Coin Bag on Orange Blocks on Red Beams #4" },
            { "9_03_00283", "Maurizio's City - Coin on Orange Blocks on Red Beams #10" },
            { "9_03_00285", "Maurizio's City - Coin on Orange Blocks on Red Beams #11" },
            { "9_03_00287", "Maurizio's City - Coin on Orange Blocks on Red Beams #12" },
        };

        [Description("Maurizio's City - Floating Orange Blocks With Coins (Closer Coins)")]
        public static Dictionary<string, string> MauriziosCityFloatingOrangeBlockCloserCoins = new()
        {
            { "9_03_00367", "Maurizio's City - Coin on Floating Orange Blocks #1" },
            { "9_03_00368", "Maurizio's City - Coin on Floating Orange Blocks #2" },
            { "9_03_00369", "Maurizio's City - Coin on Floating Orange Blocks #3" },
            { "9_03_00364", "Maurizio's City - Coin on Floating Orange Blocks #4" },
            { "9_03_00366", "Maurizio's City - Coin on Floating Orange Blocks #5" },
        };

        [Description("Maurizio's City - Floating Orange Blocks With Coins (Further Coins)")]
        public static Dictionary<string, string> MauriziosCityFloatingOrangeBlockCoins = new()
        {
            { "9_03_00365", "Maurizio's City - Chest on Floating Orange Blocks" },
            { "9_03_00361", "Maurizio's City - Coin on Floating Orange Blocks #6" },
            { "9_03_00362", "Maurizio's City - Coin on Floating Orange Blocks #7" },
            { "9_03_00363", "Maurizio's City - Coin on Floating Orange Blocks #8" },
        };

        [Description("Maurizio's City - Floating Orange Blocks With Bunny")]
        public static Dictionary<string, string> MauriziosCityFloatingOrangeBlockBunny = new()
        {
            { "9_02_00000", "Maurizio's City - Bunny - On Orange Blocks" }
        };

        [Description("Purple Tunnel")]
        public static Dictionary<string, string> PurpleTunnel = new()
        {
            { "9_01_00005", "Purple Tunnel - Gear" },
            { "9_02_00001", "Purple Tunnel - Bunny" },
        };

        [Description("Maurizio's City Hat World")]
        public static Dictionary<string, string> MauriziosCityHatWorld = new()
        {
            { "9_07_00002", "Purchase Top Hat" },
            { "9_07_00001", "Purchase Propeller Cap" },
            { "9_07_00000", "Purchase No Hat" },
            { "9_07_00022", "Purchase Spoiler" },
            { "9_07_00023", "Purchase Police Lights" },
        };

        public static Dictionary<string, string> MauriziosCitySpecialRules = new()
        {
            { "Purple Tunnel - Gear", "B1/J1" },
            { "Purple Tunnel - Bunny", "X2/J1 & B1 | X1+J1 | J2" },
            { "Maurizio's City - Coin on Red Beams on Lower Middle Level #4", "X3/J1/B1" },
            { "Maurizio's City - Coin on Pink House Roof on Upper Level #3", $"B1/J1 | {{{GetDescription(nameof(MauriziosCityCheckpointBuildingOnUpperLevel))}}}" },
            { "Maurizio's City - Bunny - On Top of Maurizio's Building", "B2 & X3/J1 | X2+B1+J1 | X3+J1" },
            { "Maurizio's City - Gear - On Brown Building Near Large Red Beam Structure", "X1/B1" },
        };

        #endregion

        #region Crash Test Industries

        [Description("Crash Test Industries - Starting Area")]
        public static Dictionary<string, string> CrashTestIndustriesStartingArea = new()
        {
            { "10_03_00108", "Crash Test Industries - Coin Behind Start #1" },
            { "10_03_00111", "Crash Test Industries - Coin Behind Start #2" },
            { "10_03_00125", "Crash Test Industries - Coin Behind Start #3" },
            { "10_03_00124", "Crash Test Industries - Coin Bag Behind Start" },
            { "10_03_00123", "Crash Test Industries - Coin Behind Start #4" },
            { "10_03_00110", "Crash Test Industries - Coin Behind Start #5" },
            { "10_03_00107", "Crash Test Industries - Coin Behind Start #6" },
            { "10_21_00004", "Crash Test Industries - Cheese by Hat World" }
        };

        [Description("Crash Test Industries - Pipes Above Starting Area")]
        public static Dictionary<string, string> CrashTestIndustriesPipesAboveStartingArea = new()
        {
            { "10_03_00166", "Crash Test Industries - Coin on Pipe Above Starting Area #1" },
            { "10_03_00165", "Crash Test Industries - Coin on Pipe Above Starting Area #2" },
            { "10_03_00164", "Crash Test Industries - Coin on Pipe Above Starting Area #3" },
            { "10_03_00163", "Crash Test Industries - Coin on Pipe Above Starting Area #4" },
            { "10_01_00007", "Crash Test Industries - Gear - On Pipe Above Starting Area" },
        };

        [Description("Crash Test Industries - Ledge Below Starting Area")]
        public static Dictionary<string, string> CrashTestIndustriesLedgeBelowStart = new()
        {
            { "10_03_00018", "Crash Test Industries - Coin Bag on Ledge Below Starting Area #1" },
            { "10_03_00017", "Crash Test Industries - Coin on Ledge Below Starting Area #1" },
            { "10_03_00016", "Crash Test Industries - Coin on Ledge Below Starting Area #2" },
            { "10_03_00015", "Crash Test Industries - Coin on Ledge Below Starting Area #3" },
            { "10_03_00014", "Crash Test Industries - Coin on Ledge Below Starting Area #4" },
            { "10_03_00013", "Crash Test Industries - Coin on Ledge Below Starting Area #5" },
            { "10_03_00012", "Crash Test Industries - Coin on Ledge Below Starting Area #6" },
            { "10_03_00011", "Crash Test Industries - Coin on Ledge Below Starting Area #7" },
            { "10_03_00010", "Crash Test Industries - Coin on Ledge Below Starting Area #8" },
            { "10_03_00009", "Crash Test Industries - Coin on Ledge Below Starting Area #9" },
            { "10_03_00008", "Crash Test Industries - Coin Bag on Ledge Below Starting Area #2" },
            { "10_03_00007", "Crash Test Industries - Chest on Ledge Below Starting Area" },
            { "10_03_00006", "Crash Test Industries - Coin on Ledge Below Starting Area #10" },
            { "10_03_00005", "Crash Test Industries - Coin on Ledge Below Starting Area #11" },
            { "10_03_00004", "Crash Test Industries - Coin on Ledge Below Starting Area #12" },
            { "10_03_00003", "Crash Test Industries - Coin on Ledge Below Starting Area #13" },
            { "10_03_00002", "Crash Test Industries - Coin on Ledge Below Starting Area #14" },
            { "10_01_00014", "Crash Test Industries - Gear - Ledge Below Starting Area" },
        };

        [Description("Crash Test Industries - Hat World Hat")]
        public static Dictionary<string, string> CrashTestIndustriesHatWorldHat = new()
        {
            { "10_03_00228", "Crash Test Industries - Coin on Hat World Hat #1" },
            { "10_03_00227", "Crash Test Industries - Coin Bag on Hat World Hat #1" },
            { "10_03_00226", "Crash Test Industries - Coin on Hat World Hat #2" },
            { "10_03_00231", "Crash Test Industries - Coin Bag on Hat World Hat #2" },
            { "10_03_00230", "Crash Test Industries - Safe on Hat World Hat" },
            { "10_03_00229", "Crash Test Industries - Coin Bag on Hat World Hat #3" },
            { "10_03_00234", "Crash Test Industries - Coin on Hat World Hat #3" },
            { "10_03_00233", "Crash Test Industries - Coin Bag on Hat World Hat #4" },
            { "10_03_00232", "Crash Test Industries - Coin on Hat World Hat #4" },
        };

        [Description("Crash Test Industries - Pipes Left of First Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesPipesLeftOfFirstConveyor = new()
        {
            { "10_03_00113", "Crash Test Industries - Coin on Pipe Left of First Conveyor Belt #1" },
            { "10_03_00112", "Crash Test Industries - Coin on Pipe Left of First Conveyor Belt #2" },
            { "10_03_00115", "Crash Test Industries - Chest on Pipe Left of First Conveyor Belt #1" },
            { "10_03_00114", "Crash Test Industries - Chest on Pipe Left of First Conveyor Belt #2" },
            { "10_03_00117", "Crash Test Industries - Coin on Pipe Left of First Conveyor Belt #3" },
            { "10_03_00116", "Crash Test Industries - Coin on Pipe Left of First Conveyor Belt #4" },
            { "10_03_00119", "Crash Test Industries - Chest on Pipe Left of First Conveyor Belt #3" },
            { "10_03_00118", "Crash Test Industries - Chest on Pipe Left of First Conveyor Belt #4" },
            { "10_03_00121", "Crash Test Industries - Coin on Pipe Left of First Conveyor Belt #5" },
            { "10_03_00120", "Crash Test Industries - Coin on Pipe Left of First Conveyor Belt #6" },
        };

        [Description("Crash Test Industries - After First Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesAfterFirstConveyorBelt = new()
        {
            { "10_09_00108", "Crash Test Industries - Checkpoint After First Conveyor Belt" },
        };

        [Description("Crash Test Industries - Left Before Second Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesLeftBeforeSecondConveyorBelt = new()
        {
            { "10_21_00005", "Crash Test Industries - Cheese Left Before Second Conveyor Belt" },
        };

        [Description("Crash Test Industries - High Ground Left Before Second Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesHighGroundLeftBeforeSecondConveyorBelt = new()
        {
            { "10_03_00149", "Crash Test Industries - Coin on Platform Left of Second Conveyor Belt #1" },
            { "10_03_00150", "Crash Test Industries - Coin on Platform Left of Second Conveyor Belt #2" },
            { "10_03_00151", "Crash Test Industries - Coin on Platform Left of Second Conveyor Belt #3" },
            { "10_01_00000", "Crash Test Industries - Gear - Platform Left of Second Conveyor Belt" },
            { "10_03_00173", "Crash Test Industries - Coin on Wall Pipes Left of Second Conveyor Belt #1" },
            { "10_03_00172", "Crash Test Industries - Coin on Wall Pipes Left of Second Conveyor Belt #2" },
            { "10_03_00171", "Crash Test Industries - Coin on Wall Pipes Left of Second Conveyor Belt #3" },
            { "10_03_00170", "Crash Test Industries - Coin on Wall Pipes Left of Second Conveyor Belt #4" },
            { "10_03_00169", "Crash Test Industries - Coin on Wall Pipes Left of Second Conveyor Belt #5" },
            { "10_03_00168", "Crash Test Industries - Coin on Wall Pipes Left of Second Conveyor Belt #6" },
            { "10_03_00167", "Crash Test Industries - Coin on Wall Pipes Left of Second Conveyor Belt #7" },
            { "10_03_00148", "Crash Test Industries - Coin on Wall Pipes Left of First Conveyor Belt #1" },
            { "10_03_00147", "Crash Test Industries - Coin on Wall Pipes Left of First Conveyor Belt #2" },
            { "10_03_00146", "Crash Test Industries - Coin on Wall Pipes Left of First Conveyor Belt #3" },
            { "10_03_00145", "Crash Test Industries - Coin on Wall Pipes Left of First Conveyor Belt #4" },
            { "10_03_00144", "Crash Test Industries - Coin on Wall Pipes Left of First Conveyor Belt #5" },
            { "10_03_00143", "Crash Test Industries - Coin on Wall Pipes Left of First Conveyor Belt #6" },
        };

        [Description("Crash Test Industries - Pipe Arches Right of Second Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesPipesRightOfSecondConveyorBelt = new()
        {
            { "10_03_00236", "Crash Test Industries - Coin on Lower Pipe Arch Right of Second Conveyor Belt #1" },
            { "10_03_00237", "Crash Test Industries - Coin on Lower Pipe Arch Right of Second Conveyor Belt #2" },
            { "10_03_00273", "Crash Test Industries - Coin on Lower Pipe Arch Right of Second Conveyor Belt #3" },
            { "10_03_00274", "Crash Test Industries - Coin on Lower Pipe Arch Right of Second Conveyor Belt #4" },
            { "10_03_00275", "Crash Test Industries - Coin on Lower Pipe Arch Right of Second Conveyor Belt #5" },
            { "10_03_00276", "Crash Test Industries - Coin on Lower Pipe Arch Right of Second Conveyor Belt #6" },
            { "10_03_00277", "Crash Test Industries - Coin on Lower Pipe Arch Right of Second Conveyor Belt #7" },
            { "10_03_00278", "Crash Test Industries - Coin on Lower Pipe Arch Right of Second Conveyor Belt #8" },
            { "10_03_00295", "Crash Test Industries - Coin on Middle Pipe Arch Right of Second Conveyor Belt #1" },
            { "10_03_00296", "Crash Test Industries - Coin on Middle Pipe Arch Right of Second Conveyor Belt #2" },
            { "10_03_00297", "Crash Test Industries - Coin on Middle Pipe Arch Right of Second Conveyor Belt #3" },
            { "10_03_00298", "Crash Test Industries - Coin on Middle Pipe Arch Right of Second Conveyor Belt #4" },
            { "10_03_00299", "Crash Test Industries - Coin on Middle Pipe Arch Right of Second Conveyor Belt #5" },
            { "10_03_00350", "Crash Test Industries - Coin on Highest Pipe Arch Right of Second Conveyor Belt #1" },
            { "10_03_00351", "Crash Test Industries - Coin on Highest Pipe Arch Right of Second Conveyor Belt #2" },
            { "10_03_00352", "Crash Test Industries - Coin on Highest Pipe Arch Right of Second Conveyor Belt #3" },
            { "10_03_00353", "Crash Test Industries - Coin on Highest Pipe Arch Right of Second Conveyor Belt #4" },
            { "10_03_00354", "Crash Test Industries - Coin on Highest Pipe Arch Right of Second Conveyor Belt #5" },
            { "10_03_00355", "Crash Test Industries - Coin on Highest Pipe Arch Right of Second Conveyor Belt #6" },
            { "10_01_00009", "Crash Test Industries - Gear - Pipe Arches Right of Second Conveyor Belt" },
        };

        [Description("Crash Test Industries - After Second Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesAfterSecondConveyorBelt = new()
        {
            { "10_09_00272", "Crash Test Industries - Checkpoint After Second Conveyor Belt" },
            { "10_01_00001", "Crash Test Industries - Gear - On Archway After Second Conveyor Belt" },
            { "10_21_00001", "Crash Test Industries - Cheese Before Third Conveyor Belt" }
        };

        [Description("Crash Test Industries - Platforms Above Second Checkpoint Area")]
        public static Dictionary<string, string> CrashTestIndustriesPlatformsAboveSecondCheckpointArea = new()
        {
            { "10_03_00204", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #1" },
            { "10_03_00205", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #2" },
            { "10_03_00206", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #3" },
            { "10_03_00207", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #4" },
            { "10_03_00208", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #5" },
            { "10_03_00209", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #6" },
            { "10_03_00210", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #7" },
            { "10_03_00211", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #8" },
            { "10_03_00212", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #9" },
            { "10_03_00213", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #10" },
            { "10_03_00214", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #11" },
            { "10_03_00215", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #12" },
            { "10_03_00216", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #13" },
            { "10_03_00217", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #14" },
            { "10_03_00218", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #15" },
            { "10_03_00219", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #16" },
            { "10_03_00220", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #17" },
            { "10_03_00221", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #18" },
            { "10_03_00222", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #19" },
            { "10_03_00223", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #20" },
            { "10_03_00224", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #21" },
            { "10_03_00238", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #22" },
            { "10_03_00263", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #23" },
            { "10_03_00279", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #24" },
            { "10_03_00283", "Crash Test Industries - Coin on Platform Left of Archway After Second Conveyor Belt #25" },
            { "10_03_00300", "Crash Test Industries - Coin Bag on Platform Left of Archway After Second Conveyor Belt" },
            { "10_03_00202", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #1" },
            { "10_03_00201", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #2" },
            { "10_03_00200", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #3" },
            { "10_03_00199", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #4" },
            { "10_03_00198", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #5" },
            { "10_03_00197", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #6" },
            { "10_03_00196", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #7" },
            { "10_03_00195", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #8" },
            { "10_03_00194", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #9" },
            { "10_03_00193", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #10" },
            { "10_03_00192", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #11" },
            { "10_03_00191", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #12" },
            { "10_03_00190", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #13" },
            { "10_03_00189", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #14" },
            { "10_03_00188", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #15" },
            { "10_03_00187", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #16" },
            { "10_03_00186", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #17" },
            { "10_03_00185", "Crash Test Industries - Coin on Platform Right of Archway After Second Conveyor Belt #18" },
        };

        [Description("Crash Test Industries - Path Along Wall Right of Second Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesWallPathwayRightOfSecondConveyorBelt = new()
        {
            { "10_03_00184", "Crash Test Industries - Coin on Wall Conveyor Belt Right of Second Conveyor Belt #1" },
            { "10_03_00183", "Crash Test Industries - Coin on Wall Conveyor Belt Right of Second Conveyor Belt #2" },
            { "10_03_00182", "Crash Test Industries - Coin on Wall Conveyor Belt Right of Second Conveyor Belt #3" },
            { "10_03_00181", "Crash Test Industries - Coin on Wall Conveyor Belt Right of Second Conveyor Belt #4" },
            { "10_03_00180", "Crash Test Industries - Coin on Wall Conveyor Belt Right of Second Conveyor Belt #5" },
            { "10_03_00179", "Crash Test Industries - Coin Bag on Wall Conveyor Belt Right of Second Conveyor Belt" },
            { "10_03_00178", "Crash Test Industries - Coin on Wall Conveyor Belt Right of Second Conveyor Belt #6" },
            { "10_03_00177", "Crash Test Industries - Coin on Wall Conveyor Belt Right of Second Conveyor Belt #7" },
            { "10_03_00176", "Crash Test Industries - Coin on Wall Conveyor Belt Right of Second Conveyor Belt #8" },
            { "10_03_00175", "Crash Test Industries - Coin on Wall Conveyor Belt Right of Second Conveyor Belt #9" },
            { "10_03_00174", "Crash Test Industries - Coin on Wall Conveyor Belt Right of Second Conveyor Belt #10" },
            { "10_03_00286", "Crash Test Industries - Coin on Path Above First Checkpoint Area #1" },
            { "10_03_00287", "Crash Test Industries - Coin on Path Above First Checkpoint Area #2" },
            { "10_03_00288", "Crash Test Industries - Coin on Path Above First Checkpoint Area #3" },
            { "10_03_00289", "Crash Test Industries - Coin on Path Above First Checkpoint Area #4" },
            { "10_03_00290", "Crash Test Industries - Coin on Path Above First Checkpoint Area #5" },
            { "10_03_00291", "Crash Test Industries - Coin on Path Above First Checkpoint Area #6" },
            { "10_03_00292", "Crash Test Industries - Coin on Path Above First Checkpoint Area #7" },
            { "10_03_00293", "Crash Test Industries - Coin Bag on Path Above First Checkpoint Area" },
            { "10_03_00294", "Crash Test Industries - Chest on Path Above First Checkpoint Area" },
            { "10_03_00306", "Crash Test Industries - Coin Between Paths Above First Checkpoint Area #1" },
            { "10_03_00314", "Crash Test Industries - Coin Between Paths Above First Checkpoint Area #2" },
            { "10_03_00349", "Crash Test Industries - Coin Between Paths Above First Checkpoint Area #3" },
            { "10_03_00285", "Crash Test Industries - Coin in Air Along Right Wall Towards Starting Area #1" },
            { "10_03_00302", "Crash Test Industries - Coin in Air Along Right Wall Towards Starting Area #2" },
            { "10_03_00305", "Crash Test Industries - Coin in Air Along Right Wall Towards Starting Area #3" },
            { "10_03_00313", "Crash Test Industries - Coin in Air Along Right Wall Towards Starting Area #4" },
        };

        [Description("Crash Test Industries - Path Above Second Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesPathAboveSecondConveyorBelt = new()
        {
            { "10_03_00318", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #1" },
            { "10_03_00319", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #2" },
            { "10_03_00320", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #3" },
            { "10_03_00321", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #4" },
            { "10_03_00322", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #5" },
            { "10_03_00323", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #6" },
            { "10_03_00324", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #7" },
            { "10_03_00325", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #8" },
            { "10_03_00326", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #9" },
            { "10_03_00327", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #10" },
            { "10_03_00328", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #11" },
            { "10_03_00329", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #12" },
            { "10_03_00330", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #13" },
            { "10_03_00331", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #14" },
            { "10_03_00332", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #15" },
            { "10_03_00333", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #16" },
            { "10_03_00334", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #17" },
            { "10_03_00335", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #18" },
            { "10_03_00336", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #19" },
            { "10_03_00337", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #20" },
            { "10_03_00338", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #21" },
            { "10_03_00339", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #22" },
            { "10_03_00340", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #23" },
            { "10_03_00341", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #24" },
            { "10_03_00342", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #25" },
            { "10_03_00343", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #26" },
            { "10_03_00344", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #27" },
            { "10_03_00345", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #28" },
            { "10_03_00346", "Crash Test Industries - Coin on Pathway Above Second Conveyor Belt #29" },
            { "10_01_00002", "Crash Test Industries - Gear - Above Second Conveyor Belt" },
        };


        [Description("Crash Test Industries - High Ducts Right of Starting Area")]
        public static Dictionary<string, string> CrashTestIndustriesHighDuctsRightOfStartingArea = new()
        {
            { "10_03_00362", "Crash Test Industries - Coin on First High Duct Right of Starting Area #1" },
            { "10_03_00361", "Crash Test Industries - Coin on First High Duct Right of Starting Area #2" },
            { "10_03_00360", "Crash Test Industries - Coin on First High Duct Right of Starting Area #3" },
            { "10_03_00359", "Crash Test Industries - Coin on First High Duct Right of Starting Area #4" },
            { "10_03_00404", "Crash Test Industries - Coin on Second High Duct Right of Starting Area #1" },
            { "10_03_00403", "Crash Test Industries - Coin on Second High Duct Right of Starting Area #2" },
            { "10_03_00402", "Crash Test Industries - Coin on Second High Duct Right of Starting Area #3" },
            { "10_03_00401", "Crash Test Industries - Coin on Second High Duct Right of Starting Area #4" },
            { "10_03_00400", "Crash Test Industries - Coin on Second High Duct Right of Starting Area #5" },
            { "10_03_00399", "Crash Test Industries - Coin on Second High Duct Right of Starting Area #6" },
            { "10_03_00398", "Crash Test Industries - Coin on Second High Duct Right of Starting Area #7" },
            { "10_03_00397", "Crash Test Industries - Coin on Second High Duct Right of Starting Area #8" },
            { "10_03_00396", "Crash Test Industries - Coin on Second High Duct Right of Starting Area #9" },
            { "10_03_00395", "Crash Test Industries - Coin on Second High Duct Right of Starting Area #10" },
            { "10_02_00000", "Crash Test Industries - Bunny - High Ducts Right of Starting Area" },
            { "10_03_00435", "Crash Test Industries - Coin Bag on Highest Pipes Right of Starting Area #1" },
            { "10_01_00008", "Crash Test Industries - Gear - Highest Pipes Right of Starting Area" },
            { "10_03_00433", "Crash Test Industries - Coin Bag on Highest Pipes Right of Starting Area #2" },
        };

        [Description("Crash Test Industries - Higher Platforms Above Second Checkpoint Area")]
        public static Dictionary<string, string> CrashTestIndustriesHigherPlatformsAboveSecondCheckpointArea = new()
        {
            { "10_03_00317", "Crash Test Industries - Coin on Platform High Above Third Conveyor Belt #1" },
            { "10_03_00316", "Crash Test Industries - Coin on Platform High Above Third Conveyor Belt #2" },
            { "10_03_00315", "Crash Test Industries - Coin on Platform High Above Third Conveyor Belt #3" },
            { "10_03_00357", "Crash Test Industries - Coin on Platform High Above Third Conveyor Belt #4" },
            { "10_03_00363", "Crash Test Industries - Coin on Platform High Above Third Conveyor Belt #5" },
            { "10_03_00370", "Crash Test Industries - Coin on Platform High Above Third Conveyor Belt #6" },
            { "10_03_00393", "Crash Test Industries - Chest on Platform High Above Third Conveyor Belt" },
            { "10_01_00003", "Crash Test Industries - Gear - Platform High Above Third Conveyor Belt" },
        };

        [Description("Crash Test Industries - Orange Bridge Left of Third Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesOrangeBridgeLeftOfThirdConveyorBelt = new()
        {
            { "10_03_00127", "Crash Test Industries - Coin on Orange Block Bridge Left of Third Conveyor Belt #1" },
            { "10_03_00128", "Crash Test Industries - Coin on Orange Block Bridge Left of Third Conveyor Belt #2" },
            { "10_03_00129", "Crash Test Industries - Coin on Orange Block Bridge Left of Third Conveyor Belt #3" },
            { "10_03_00130", "Crash Test Industries - Coin on Orange Block Bridge Left of Third Conveyor Belt #4" },
            { "10_03_00131", "Crash Test Industries - Coin on Orange Block Bridge Left of Third Conveyor Belt #5" },
            { "10_03_00132", "Crash Test Industries - Coin on Orange Block Bridge Left of Third Conveyor Belt #6" },
            { "10_03_00133", "Crash Test Industries - Coin on Orange Block Bridge Left of Third Conveyor Belt #7" },
            { "10_03_00134", "Crash Test Industries - Chest on Orange Block Bridge Left of Third Conveyor Belt" },
            { "10_03_00135", "Crash Test Industries - Coin on Orange Block Bridge Left of Third Conveyor Belt #8" },
            { "10_03_00136", "Crash Test Industries - Coin on Orange Block Bridge Left of Third Conveyor Belt #9" },
            { "10_03_00137", "Crash Test Industries - Coin on Orange Block Bridge Left of Third Conveyor Belt #10" },
            { "10_03_00138", "Crash Test Industries - Coin on Orange Block Bridge Left of Third Conveyor Belt #11" },
            { "10_03_00139", "Crash Test Industries - Coin on Orange Block Bridge Left of Third Conveyor Belt #12" },
            { "10_03_00140", "Crash Test Industries - Coin on Orange Block Bridge Left of Third Conveyor Belt #13" },
            { "10_03_00141", "Crash Test Industries - Coin on Orange Block Bridge Left of Third Conveyor Belt #14" },
        };

        [Description("Crash Test Industries - After Third Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesAfterThirdConveyorBelt = new()
        {
            { "10_03_00142", "Crash Test Industries - Coin on Ramp Left After Orange Block Bridge Left of Third Conveyor Belt #1" },
            { "10_03_00126", "Crash Test Industries - Coin on Ramp Left After Orange Block Bridge Left of Third Conveyor Belt #2" },
            { "10_03_00122", "Crash Test Industries - Coin on Ramp Left After Orange Block Bridge Left of Third Conveyor Belt #3" },
            { "10_03_00109", "Crash Test Industries - Coin on Ramp Left After Orange Block Bridge Left of Third Conveyor Belt #4" },
            { "10_03_00024", "Crash Test Industries - Coin on Ramp Left After Orange Block Bridge Left of Third Conveyor Belt #5" },
            { "10_09_00557", "Crash Test Industries - Left Checkpoint After Third Conveyor Belt" },
            { "10_09_00513", "Crash Test Industries - Right Checkpoint After Third Conveyor Belt" },
        };

        [Description("Crash Test Industries - High Ground Left of Third Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesHighGroundLeftAfterThirdConveyorBelt = new()
        {
            { "10_03_00225", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #1" },
            { "10_03_00235", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #2" },
            { "10_03_00259", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #3" },
            { "10_03_00255", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #4" },
            { "10_03_00251", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #5" },
            { "10_03_00247", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #6" },
            { "10_03_00245", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #7" },
            { "10_03_00243", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #8" },
            { "10_03_00239", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #9" },
            { "10_03_00240", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #10" },
            { "10_03_00241", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #11" },
            { "10_03_00242", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #12" },
            { "10_03_00244", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #13" },
            { "10_03_00246", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #14" },
            { "10_03_00248", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #15" },
            { "10_03_00252", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #16" },
            { "10_03_00256", "Crash Test Industries - Coin on Path Segment Left of Third Conveyor Belt #17" },
            { "10_01_00004", "Crash Test Industries - Gear - Path Segment Left of Third Conveyor Belt" },
            { "10_03_00280", "Crash Test Industries - Coin on Duct Left of Third Conveyor Belt #1" },
            { "10_03_00281", "Crash Test Industries - Coin on Duct Left of Third Conveyor Belt #2" },
            { "10_03_00282", "Crash Test Industries - Coin on Duct Left of Third Conveyor Belt #3" },
            { "10_03_00284", "Crash Test Industries - Coin on Duct Left of Third Conveyor Belt #4" },
            { "10_03_00301", "Crash Test Industries - Coin on Duct Left of Third Conveyor Belt #5" },
            { "10_03_00303", "Crash Test Industries - Coin on Duct Left of Third Conveyor Belt #6" },
            { "10_03_00312", "Crash Test Industries - Coin on Duct Left of Third Conveyor Belt #7" },
            { "10_03_00348", "Crash Test Industries - Coin on Duct Left of Third Conveyor Belt #8" },
            { "10_03_00358", "Crash Test Industries - Coin on Duct Left of Third Conveyor Belt #9" },
            { "10_02_00001", "Crash Test Industries - Bunny - Hidden Between Ducts Left of Third Conveyor Belt" },
        };

        [Description("Crash Test Industries - Higher Ground Left of Third Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesHigherGroundLeftAfterThirdConveyorBelt = new()
        {
            { "10_03_00419", "Crash Test Industries - Coin on Uppermost Duct Left of Third Conveyor Belt #1" },
            { "10_03_00418", "Crash Test Industries - Coin on Uppermost Duct Left of Third Conveyor Belt #2" },
            { "10_03_00417", "Crash Test Industries - Coin on Uppermost Duct Left of Third Conveyor Belt #3" },
            { "10_03_00416", "Crash Test Industries - Coin on Uppermost Duct Left of Third Conveyor Belt #4" },
            { "10_03_00415", "Crash Test Industries - Coin on Uppermost Duct Left of Third Conveyor Belt #5" },
            { "10_03_00414", "Crash Test Industries - Coin on Uppermost Duct Left of Third Conveyor Belt #6" },
            { "10_03_00413", "Crash Test Industries - Coin on Uppermost Duct Left of Third Conveyor Belt #7" },
            { "10_03_00412", "Crash Test Industries - Coin Inside Duct Enclosure Left of Third Conveyor Belt #1" },
            { "10_03_00411", "Crash Test Industries - Coin Bag Inside Duct Enclosure Left of Third Conveyor Belt #1" },
            { "10_03_00409", "Crash Test Industries - Coin Bag Inside Duct Enclosure Left of Third Conveyor Belt #2" },
            { "10_03_00408", "Crash Test Industries - Coin Inside Duct Enclosure Left of Third Conveyor Belt #2" },
            { "10_01_00010", "Crash Test Industries - Gear - Inside Duct Enclosure Left of Third Conveyor Belt" },
        };

        [Description("Crash Test Industries - Platform Right After Third Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesPlatformRightAfterThirdConveyorBelt = new()
        {
            { "10_03_00032", "Crash Test Industries - Coin on First Platform Right After Third Conveyor Belt #1" },
            { "10_03_00028", "Crash Test Industries - Coin on First Platform Right After Third Conveyor Belt #2" },
            { "10_03_00031", "Crash Test Industries - Coin on First Platform Right After Third Conveyor Belt #3" },
            { "10_03_00027", "Crash Test Industries - Coin on First Platform Right After Third Conveyor Belt #4" },
            { "10_03_00030", "Crash Test Industries - Coin on First Platform Right After Third Conveyor Belt #5" },
            { "10_03_00026", "Crash Test Industries - Coin on First Platform Right After Third Conveyor Belt #6" },
            { "10_03_00029", "Crash Test Industries - Coin on First Platform Right After Third Conveyor Belt #7" },
            { "10_03_00025", "Crash Test Industries - Coin on First Platform Right After Third Conveyor Belt #8" },
        };

        [Description("Crash Test Industries - Spiral Pipe Right of Third Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesSpiralPipeRightOfThirdConveyorBelt = new()
        {
            { "10_03_00261", "Crash Test Industries - Coin on Second Platform Right After Third Conveyor Belt #1" },
            { "10_03_00262", "Crash Test Industries - Coin on Second Platform Right After Third Conveyor Belt #2" },
            { "10_03_00257", "Crash Test Industries - Coin on Second Platform Right After Third Conveyor Belt #3" },
            { "10_03_00258", "Crash Test Industries - Coin on Second Platform Right After Third Conveyor Belt #4" },
            { "10_03_00253", "Crash Test Industries - Coin on Second Platform Right After Third Conveyor Belt #5" },
            { "10_03_00254", "Crash Test Industries - Coin on Second Platform Right After Third Conveyor Belt #6" },
            { "10_03_00249", "Crash Test Industries - Coin on Second Platform Right After Third Conveyor Belt #7" },
            { "10_03_00250", "Crash Test Industries - Coin on Second Platform Right After Third Conveyor Belt #8" },
            { "10_03_00019", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #1" },
            { "10_03_00020", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #2" },
            { "10_03_00021", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #3" },
            { "10_03_00022", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #4" },
            { "10_03_00023", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #5" },
            { "10_03_00161", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #6" },
            { "10_03_00160", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #7" },
            { "10_03_00159", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #8" },
            { "10_03_00158", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #9" },
            { "10_03_00157", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #10" },
            { "10_03_00156", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #11" },
            { "10_03_00155", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #12" },
            { "10_03_00154", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #13" },
            { "10_03_00153", "Crash Test Industries - Coin Bag on Spiral Pipe Right of Third Conveyor Belt" },
            { "10_03_00264", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #14" },
            { "10_03_00265", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #15" },
            { "10_03_00266", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #16" },
            { "10_03_00267", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #17" },
            { "10_03_00268", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #18" },
            { "10_03_00269", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #19" },
            { "10_03_00270", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #20" },
            { "10_03_00271", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #21" },
            { "10_03_00272", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #22" },
            { "10_03_00369", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #23" },
            { "10_03_00368", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #24" },
            { "10_03_00367", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #25" },
            { "10_03_00366", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #26" },
            { "10_03_00365", "Crash Test Industries - Coin on Spiral Pipe Right of Third Conveyor Belt #27" },
            { "10_01_00011", "Crash Test Industries - Gear - Spiral Pipe Right of Third Conveyor Belt" },
        };

        [Description("Crash Test Industries - Third Platform Right After Third Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesThirdPlatformRightAfterThirdConveyorBelt = new()
        {
            { "10_03_00307", "Crash Test Industries - Coin on Third Platform Right After Third Conveyor Belt #1" },
            { "10_03_00308", "Crash Test Industries - Coin on Third Platform Right After Third Conveyor Belt #2" },
            { "10_03_00309", "Crash Test Industries - Coin on Third Platform Right After Third Conveyor Belt #3" },
            { "10_03_00310", "Crash Test Industries - Coin on Third Platform Right After Third Conveyor Belt #4" },
            { "10_03_00311", "Crash Test Industries - Coin on Third Platform Right After Third Conveyor Belt #5" },
        };

        [Description("Crash Test Industries - Uppermost Platforms After Third Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesUppermostPlatformsRightAfterThirdConveyorBelt = new()
        {
            { "10_09_00358", "Crash Test Industries - Checkpoint on Fourth Platform Right After Third Conveyor Belt" },
            { "10_03_00405", "Crash Test Industries - Coin on Fourth Platform Right After Third Conveyor Belt #1" },
            { "10_03_00406", "Crash Test Industries - Coin on Fourth Platform Right After Third Conveyor Belt #2" },
            { "10_03_00407", "Crash Test Industries - Coin on Fourth Platform Right After Third Conveyor Belt #3" },
            { "10_03_00420", "Crash Test Industries - Coin on Fourth Platform Right After Third Conveyor Belt #4" },
            { "10_03_00423", "Crash Test Industries - Coin on Fourth Platform Right After Third Conveyor Belt #5" },
            { "10_03_00431", "Crash Test Industries - Coin on Fourth Platform Right After Third Conveyor Belt #6" },
            { "10_03_00443", "Crash Test Industries - Coin on First Small Conveyor Belt Above Upper Checkpoint Platform #1" },
            { "10_03_00444", "Crash Test Industries - Coin on First Small Conveyor Belt Above Upper Checkpoint Platform #2" },
            { "10_03_00445", "Crash Test Industries - Coin on First Small Conveyor Belt Above Upper Checkpoint Platform #3" },
            { "10_03_00440", "Crash Test Industries - Coin on Second Small Conveyor Belt Above Upper Checkpoint Platform #1" },
            { "10_03_00441", "Crash Test Industries - Coin on Second Small Conveyor Belt Above Upper Checkpoint Platform #2" },
            { "10_03_00442", "Crash Test Industries - Coin Bag on Second Small Conveyor Belt Above Upper Checkpoint Platform" },
            { "10_03_00437", "Crash Test Industries - Coin on Third Small Conveyor Belt Above Upper Checkpoint Platform #1" },
            { "10_03_00438", "Crash Test Industries - Coin on Third Small Conveyor Belt Above Upper Checkpoint Platform #2" },
            { "10_03_00439", "Crash Test Industries - Coin Bag on Third Small Conveyor Belt Above Upper Checkpoint Platform" },
            { "10_01_00006", "Crash Test Industries - Gear - Platform Path Right After Third Conveyor Belt" },
            { "10_03_00424", "Crash Test Industries - Coin on Ducts Above Final Conveyor Belt #1" },
            { "10_03_00425", "Crash Test Industries - Coin on Ducts Above Final Conveyor Belt #2" },
            { "10_03_00426", "Crash Test Industries - Coin on Ducts Above Final Conveyor Belt #3" },
            { "10_03_00427", "Crash Test Industries - Coin on Ducts Above Final Conveyor Belt #4" },
            { "10_03_00428", "Crash Test Industries - Coin on Ducts Above Final Conveyor Belt #5" },
            { "10_03_00429", "Crash Test Industries - Coin on Ducts Above Final Conveyor Belt #6" },
            { "10_02_00002", "Crash Test Industries - Bunny - On Ducts Above Final Conveyor Belt" },
            { "10_01_00013", "Crash Test Industries - Gear - On Pipe Platform Above Final Conveyor Belt" },
            { "10_03_00381", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #1" },
            { "10_03_00380", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #2" },
            { "10_03_00379", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #3" },
            { "10_03_00378", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #4" },
            { "10_03_00377", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #5" },
            { "10_03_00376", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #6" },
            { "10_03_00375", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #7" },
            { "10_03_00374", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #8" },
            { "10_03_00373", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #9" },
            { "10_03_00372", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #10" },
            { "10_03_00371", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #11" },
            { "10_03_00391", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #12" },
            { "10_03_00390", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #13" },
            { "10_03_00389", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #14" },
            { "10_03_00388", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #15" },
            { "10_03_00387", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #16" },
            { "10_03_00386", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #17" },
            { "10_03_00385", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #18" },
            { "10_03_00384", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #19" },
            { "10_03_00383", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #20" },
            { "10_03_00382", "Crash Test Industries - Coin on Pipe Platform Above Final Conveyor Belt #21" },
        };

        [Description("Crash Test Industries - Hidden Coins Above Final Conveyor Belt")]
        public static Dictionary<string, string> CrashTestIndustriesHiddenCoinsAboveFinalConveyorBelt = new()
        {
            { "10_03_00421", "Crash Test Industries - Coin Under Thin Conveyor Belt Above Final Conveyor Belt #1" },
            { "10_03_00422", "Crash Test Industries - Coin Under Thin Conveyor Belt Above Final Conveyor Belt #2" },
        };

        [Description("Crash Test Industries - Orange Switch Platform")]
        public static Dictionary<string, string> CrashTestIndustriesOrangeSwitchPlatform = new()
        {
            { "10_00_00001", "Crash Test Industries - Orange Switch" },
        };

        [Description("Crash Test Industries - Final Orange Block Bridge")]
        public static Dictionary<string, string> CrashTestIndustriesFinalOrangeBridge = new()
        {
            { "10_03_00033", "Crash Test Industries - Coin on Final Orange Bridge #1" },
            { "10_03_00034", "Crash Test Industries - Coin on Final Orange Bridge #2" },
            { "10_03_00035", "Crash Test Industries - Coin on Final Orange Bridge #3" },
            { "10_03_00036", "Crash Test Industries - Coin on Final Orange Bridge #4" },
            { "10_03_00037", "Crash Test Industries - Coin on Final Orange Bridge #5" },
            { "10_03_00038", "Crash Test Industries - Coin on Final Orange Bridge #6" },
            { "10_03_00039", "Crash Test Industries - Coin on Final Orange Bridge #7" },
            { "10_03_00040", "Crash Test Industries - Coin on Final Orange Bridge #8" },
            { "10_03_00049", "Crash Test Industries - Coin on Final Orange Bridge #9" },
            { "10_03_00050", "Crash Test Industries - Coin on Final Orange Bridge #10" },
            { "10_03_00051", "Crash Test Industries - Coin on Final Orange Bridge #11" },
        };

        [Description("Crash Test Industries - Final Area")]
        public static Dictionary<string, string> CrashTestIndustriesFinalArea = new()
        {
            { "10_01_00005", "Crash Test Industries - Gear - From Ocra Taxi Goes Smooch" },
            { "10_21_00002", "Crash Test Industries - Cheese Near Pipe-Zone Pipe" },
            { "10_03_00048", "Crash Test Industries - Coin Leading to Pipe-Zone Pipe #1" },
            { "10_03_00047", "Crash Test Industries - Coin Leading to Pipe-Zone Pipe #2" },
            { "10_03_00046", "Crash Test Industries - Coin Leading to Pipe-Zone Pipe #3" },
            { "10_03_00045", "Crash Test Industries - Coin Leading to Pipe-Zone Pipe #4" },
            { "10_03_00044", "Crash Test Industries - Coin Leading to Pipe-Zone Pipe #5" },
            { "10_03_00043", "Crash Test Industries - Coin Leading to Pipe-Zone Pipe #6" },
            { "10_03_00042", "Crash Test Industries - Coin Leading to Pipe-Zone Pipe #7" },
            { "10_03_00041", "Crash Test Industries - Coin Leading to Pipe-Zone Pipe #8" },
        };

        [Description("Crash Test Industries Hat World")]
        public static Dictionary<string, string> CrashTestIndustriesHatWorld = new()
        {
            { "10_07_00002", "Purchase Top Hat" },
            { "10_07_00001", "Purchase Propeller Cap" },
            { "10_07_00000", "Purchase No Hat" },
            { "10_07_00026", "Purchase Buzzsaw Hat" },
            { "10_07_00027", "Purchase Crusher Hat" },
        };

        [Description("Pipe-Zone - Starting Area")]
        public static Dictionary<string, string> PipeZoneStartingArea = new()
        {
            { "10_09_00988", "Pipe-Zone - Checkpoint" },
        };

        [Description("Pipe-Zone - Final Area")]
        public static Dictionary<string, string> PipeZoneFinalArea = new()
        {
            { "10_03_00058", "Pipe-Zone - Coin at End of Conveyor Belt #1" },
            { "10_03_00057", "Pipe-Zone - Coin at End of Conveyor Belt #2" },
            { "10_03_00056", "Pipe-Zone - Coin at End of Conveyor Belt #3" },
            { "10_03_00055", "Pipe-Zone - Coin at End of Conveyor Belt #4" },
            { "10_03_00054", "Pipe-Zone - Coin at End of Conveyor Belt #5" },
            { "10_03_00053", "Pipe-Zone - Coin at End of Conveyor Belt #6" },
            { "10_03_00052", "Pipe-Zone - Coin at End of Conveyor Belt #7" },
            { "10_03_00065", "Pipe-Zone - Coin at End of Conveyor Belt #8" },
            { "10_03_00064", "Pipe-Zone - Coin Bag at End of Conveyor Belt #1" },
            { "10_03_00063", "Pipe-Zone - Coin at End of Conveyor Belt #9" },
            { "10_03_00062", "Pipe-Zone - Coin Bag at End of Conveyor Belt #2" },
            { "10_03_00061", "Pipe-Zone - Coin at End of Conveyor Belt #10" },
            { "10_03_00060", "Pipe-Zone - Coin Bag at End of Conveyor Belt #3" },
            { "10_03_00059", "Pipe-Zone - Coin at End of Conveyor Belt #11" },
            { "10_03_00072", "Pipe-Zone - Coin at End of Conveyor Belt #12" },
            { "10_03_00071", "Pipe-Zone - Coin at End of Conveyor Belt #13" },
            { "10_03_00070", "Pipe-Zone - Coin Bag at End of Conveyor Belt #4" },
            { "10_03_00069", "Pipe-Zone - Coin at End of Conveyor Belt #14" },
            { "10_03_00068", "Pipe-Zone - Coin Bag at End of Conveyor Belt #5" },
            { "10_03_00067", "Pipe-Zone - Coin at End of Conveyor Belt #15" },
            { "10_03_00066", "Pipe-Zone - Coin at End of Conveyor Belt #16" },
            { "10_03_00078", "Pipe-Zone - Coin at End of Conveyor Belt #17" },
            { "10_03_00077", "Pipe-Zone - Coin Bag at End of Conveyor Belt #6" },
            { "10_03_00076", "Pipe-Zone - Coin at End of Conveyor Belt #18" },
            { "10_01_00012", "Pipe-Zone - Gear" },
            { "10_03_00075", "Pipe-Zone - Coin at End of Conveyor Belt #19" },
            { "10_03_00074", "Pipe-Zone - Coin Bag at End of Conveyor Belt #7" },
            { "10_03_00073", "Pipe-Zone - Coin at End of Conveyor Belt #20" },
            { "10_03_00085", "Pipe-Zone - Coin at End of Conveyor Belt #21" },
            { "10_03_00084", "Pipe-Zone - Coin Bag at End of Conveyor Belt #8" },
            { "10_03_00083", "Pipe-Zone - Coin at End of Conveyor Belt #22" },
            { "10_03_00082", "Pipe-Zone - Coin at End of Conveyor Belt #23" },
            { "10_03_00081", "Pipe-Zone - Coin Bag at End of Conveyor Belt #9" },
            { "10_03_00080", "Pipe-Zone - Coin at End of Conveyor Belt #24" },
            { "10_03_00092", "Pipe-Zone - Coin at End of Conveyor Belt #25" },
            { "10_03_00091", "Pipe-Zone - Coin at End of Conveyor Belt #26" },
            { "10_03_00090", "Pipe-Zone - Coin Bag at End of Conveyor Belt #10" },
            { "10_03_00089", "Pipe-Zone - Coin at End of Conveyor Belt #27" },
            { "10_03_00088", "Pipe-Zone - Coin Bag at End of Conveyor Belt #11" },
            { "10_03_00087", "Pipe-Zone - Coin at End of Conveyor Belt #28" },
            { "10_03_00086", "Pipe-Zone - Coin at End of Conveyor Belt #29" },
            { "10_03_00099", "Pipe-Zone - Coin at End of Conveyor Belt #30" },
            { "10_03_00098", "Pipe-Zone - Coin Bag at End of Conveyor Belt #12" },
            { "10_03_00097", "Pipe-Zone - Coin at End of Conveyor Belt #31" },
            { "10_03_00096", "Pipe-Zone - Coin Bag at End of Conveyor Belt #13" },
            { "10_03_00095", "Pipe-Zone - Coin at End of Conveyor Belt #32" },
            { "10_03_00094", "Pipe-Zone - Coin Bag at End of Conveyor Belt #14" },
            { "10_03_00093", "Pipe-Zone - Coin at End of Conveyor Belt #33" },
            { "10_03_00106", "Pipe-Zone - Coin at End of Conveyor Belt #34" },
            { "10_03_00105", "Pipe-Zone - Coin at End of Conveyor Belt #35" },
            { "10_03_00104", "Pipe-Zone - Coin at End of Conveyor Belt #36" },
            { "10_03_00103", "Pipe-Zone - Coin at End of Conveyor Belt #37" },
            { "10_03_00102", "Pipe-Zone - Coin at End of Conveyor Belt #38" },
            { "10_03_00101", "Pipe-Zone - Coin at End of Conveyor Belt #39" },
            { "10_03_00100", "Pipe-Zone - Coin at End of Conveyor Belt #40" },
            { "10_21_00000", "Pipe-Zone - Cheese on Left at End of Conveyor Belt" },
            { "10_21_00003", "Pipe-Zone - Cheese on Right at End of Conveyor Belt" },
        };

        public static Dictionary<string, string> CrashTestIndustriesSpecialRules = new()
        {
            { "Crash Test Industries - Orange Switch", "X2/PMB/PMJ" },
        };

        #endregion

        #region Morio's Mind

        [Description("Morio's Mind - Starting Area")]
        public static Dictionary<string, string> MoriosMindStartingArea = new()
        {
            { "12_09_00405", "Morio's Mind - Checkpoint Near Start" },
            { "12_21_00004", "Morio's Mind - Cheese Near Start" }
        };

        [Description("Morio's Mind - Starting Area (Laser Range)")]
        public static Dictionary<string, string> MoriosMindStartingAreaLaserRange = new()
        {
            { "12_03_00016", "Morio's Mind - Coin on Path Left of Start #1" },
            { "12_03_00017", "Morio's Mind - Coin on Path Left of Start #2" },
            { "12_03_00018", "Morio's Mind - Coin on Path Left of Start #3" },
            { "12_03_00019", "Morio's Mind - Coin on Path Left of Start #4" },
            { "12_03_00020", "Morio's Mind - Coin on Path Left of Start #5" },
            { "12_03_00021", "Morio's Mind - Coin on Path Left of Start #6" },
            { "12_03_00022", "Morio's Mind - Coin on Path Left of Start #7" },
            { "12_03_00023", "Morio's Mind - Coin on Path Left of Start #8" },
            { "12_03_00024", "Morio's Mind - Coin on Path Left of Start #9" },
            { "12_03_00025", "Morio's Mind - Coin on Path Left of Start #10" },
            { "12_03_00031", "Morio's Mind - Coin on Path Forward from Start #1" },
            { "12_03_00032", "Morio's Mind - Coin on Path Forward from Start #2" },
            { "12_03_00033", "Morio's Mind - Coin on Path Forward from Start #3" },
            { "12_03_00034", "Morio's Mind - Coin on Path Forward from Start #4" },
            { "12_03_00036", "Morio's Mind - Coin on Path Forward from Start #5" },
            { "12_03_00038", "Morio's Mind - Coin on Path Forward from Start #6" },
            { "12_03_00040", "Morio's Mind - Coin on Path Forward from Start #7" },
            { "12_21_00002", "Morio's Mind - Cheese on Path Forward from Start" },
            { "12_03_00043", "Morio's Mind - Coin on Path Forward from Start #8" },
            { "12_03_00044", "Morio's Mind - Coin on Path Forward from Start #9" },
            { "12_03_00045", "Morio's Mind - Coin on Path Forward from Start #10" },
            { "12_03_00046", "Morio's Mind - Coin on Path Forward from Start #11" },
            { "12_03_00047", "Morio's Mind - Coin on Path Forward from Start #12" },
            { "12_03_00048", "Morio's Mind - Coin on Path Forward from Start #13" },
            { "12_03_00049", "Morio's Mind - Coin on Path Forward from Start #14" },
            { "12_03_00050", "Morio's Mind - Coin on Path Forward from Start #15" },
            { "12_03_00051", "Morio's Mind - Coin on Path Forward from Start #16" },
            { "12_03_00052", "Morio's Mind - Coin on Path Forward from Start #17" },
            { "12_03_00053", "Morio's Mind - Coin on Path Forward from Start #18" },
            { "12_03_00054", "Morio's Mind - Coin on Path Forward from Start #19" },
            { "12_03_00055", "Morio's Mind - Coin on Path Forward from Start #20" },
            { "12_03_00056", "Morio's Mind - Coin on Path Forward from Start #21" },
            { "12_03_00057", "Morio's Mind - Coin on Path Forward from Start #22" },
            { "12_03_00058", "Morio's Mind - Coin on Path Forward from Start #23" },
            { "12_03_00059", "Morio's Mind - Coin on Path Forward from Start #24" },
            { "12_03_00075", "Morio's Mind - Coin on Path Forward from Start #25" },
            { "12_03_00074", "Morio's Mind - Coin on Path Forward from Start #26" },
            { "12_03_00073", "Morio's Mind - Coin on Path Forward from Start #27" },
            { "12_03_00072", "Morio's Mind - Coin on Path Forward from Start #28" },
            { "12_03_00071", "Morio's Mind - Coin on Path Forward from Start #29" },
            { "12_01_00000", "Morio's Mind - Gear - Path Forward from Start" },
            { "12_03_00015", "Morio's Mind - Coin on Path Right of Start #1" },
            { "12_03_00014", "Morio's Mind - Coin on Path Right of Start #2" },
            { "12_03_00013", "Morio's Mind - Coin on Path Right of Start #3" },
            { "12_03_00012", "Morio's Mind - Coin on Path Right of Start #4" },
            { "12_03_00011", "Morio's Mind - Coin on Path Right of Start #5" },
            { "12_03_00010", "Morio's Mind - Coin on Path Right of Start #6" },
            { "12_03_00009", "Morio's Mind - Coin on Path Right of Start #7" },
            { "12_03_00008", "Morio's Mind - Coin on Path Right of Start #8" },
            { "12_03_00007", "Morio's Mind - Coin on Path Right of Start #9" },
            { "12_03_00006", "Morio's Mind - Coin on Path Right of Start #10" },
            { "12_03_00005", "Morio's Mind - Coin on Path Right of Start #11" },
            { "12_03_00004", "Morio's Mind - Coin on Path Right of Start #12" },
            { "12_03_00003", "Morio's Mind - Coin on Path Right of Start #13" },
            { "12_03_00002", "Morio's Mind - Coin on Path Right of Start #14" },
            { "12_03_00001", "Morio's Mind - Coin on Path Right of Start #15" },
            { "12_03_00000", "Morio's Mind - Coin on Path Right of Start #16" },
            { "12_03_00102", "Morio's Mind - Coin on First Cloud on Right Path #1" },
            { "12_03_00105", "Morio's Mind - Coin on First Cloud on Right Path #2" },
            { "12_03_00108", "Morio's Mind - Coin on First Cloud on Right Path #3" },
            { "12_03_00103", "Morio's Mind - Coin on First Cloud on Right Path #4" },
            { "12_03_00109", "Morio's Mind - Coin on First Cloud on Right Path #5" },
            { "12_03_00104", "Morio's Mind - Coin on First Cloud on Right Path #6" },
            { "12_03_00107", "Morio's Mind - Coin on First Cloud on Right Path #7" },
            { "12_03_00110", "Morio's Mind - Coin on First Cloud on Right Path #8" },
            { "12_03_00111", "Morio's Mind - Coin on Second Cloud on Right Path #1" },
            { "12_03_00114", "Morio's Mind - Coin on Second Cloud on Right Path #2" },
            { "12_03_00117", "Morio's Mind - Coin on Second Cloud on Right Path #3" },
            { "12_03_00112", "Morio's Mind - Coin on Second Cloud on Right Path #4" },
            { "12_03_00118", "Morio's Mind - Coin on Second Cloud on Right Path #5" },
            { "12_03_00113", "Morio's Mind - Coin on Second Cloud on Right Path #6" },
            { "12_03_00116", "Morio's Mind - Coin on Second Cloud on Right Path #7" },
            { "12_03_00119", "Morio's Mind - Coin on Second Cloud on Right Path #8" },
            { "12_03_00120", "Morio's Mind - Coin on Path Right of Start #17" },
            { "12_03_00121", "Morio's Mind - Coin on Path Right of Start #18" },
            { "12_03_00126", "Morio's Mind - Coin on Path Right of Start #19" },
            { "12_03_00134", "Morio's Mind - Coin on Path Right of Start #20" },
            { "12_03_00138", "Morio's Mind - Coin on Path Right of Start #21" },
            { "12_03_00139", "Morio's Mind - Coin on Path Right of Start #22" },
            { "12_03_00140", "Morio's Mind - Coin on Path Right of Start #23" },
            { "12_03_00133", "Morio's Mind - Coin on Third Cloud on Right Path #1" },
            { "12_03_00132", "Morio's Mind - Coin on Third Cloud on Right Path #2" },
            { "12_03_00131", "Morio's Mind - Coin on Third Cloud on Right Path #3" },
            { "12_03_00130", "Morio's Mind - Coin on Third Cloud on Right Path #4" },
            { "12_03_00137", "Morio's Mind - Coin on Third Cloud on Right Path #5" },
            { "12_03_00129", "Morio's Mind - Coin on Third Cloud on Right Path #6" },
            { "12_03_00125", "Morio's Mind - Coin on Third Cloud on Right Path #7" },
            { "12_03_00136", "Morio's Mind - Coin on Third Cloud on Right Path #8" },
            { "12_03_00124", "Morio's Mind - Coin on Third Cloud on Right Path #9" },
            { "12_03_00135", "Morio's Mind - Coin on Third Cloud on Right Path #10" },
            { "12_03_00127", "Morio's Mind - Coin on Third Cloud on Right Path #11" },
            { "12_03_00123", "Morio's Mind - Coin on Third Cloud on Right Path #12" },
            { "12_03_00060", "Morio's Mind - Coin on Path Right of Start #24" },
            { "12_03_00061", "Morio's Mind - Coin on Path Right of Start #25" },
            { "12_03_00062", "Morio's Mind - Coin on Path Right of Start #26" },
            { "12_03_00063", "Morio's Mind - Coin on Path Right of Start #27" },
            { "12_03_00064", "Morio's Mind - Coin on Path Right of Start #28" },
            { "12_03_00065", "Morio's Mind - Coin on Path Right of Start #29" },
            { "12_03_00066", "Morio's Mind - Coin on Path Right of Start #30" },
            { "12_03_00067", "Morio's Mind - Coin on Path Right of Start #31" },
            { "12_03_00068", "Morio's Mind - Coin on Path Right of Start #32" },
            { "12_03_00069", "Morio's Mind - Coin on Path Right of Start #33" },
            { "12_03_00076", "Morio's Mind - Coin on Path Right of Start #34" },
            { "12_03_00077", "Morio's Mind - Coin on Path Right of Start #35" },
            { "12_03_00078", "Morio's Mind - Coin on Path Right of Start #36" },
            { "12_03_00079", "Morio's Mind - Coin on Path Right of Start #37" },
            { "12_03_00080", "Morio's Mind - Coin on Path Right of Start #38" },
            { "12_03_00081", "Morio's Mind - Coin on Path Right of Start #39" },
            { "12_03_00082", "Morio's Mind - Coin on Path Right of Start #40" },
            { "12_03_00083", "Morio's Mind - Coin on Path Right of Start #41" },
            { "12_03_00084", "Morio's Mind - Coin on Path Right of Start #42" },
            { "12_03_00085", "Morio's Mind - Coin on Path Right of Start #43" },
            { "12_03_00086", "Morio's Mind - Coin on Path Right of Start #44" },
            { "12_03_00087", "Morio's Mind - Coin on Path Right of Start #45" },
            { "12_03_00088", "Morio's Mind - Coin on Path Right of Start #46" },
            { "12_03_00089", "Morio's Mind - Coin on Path Right of Start #47" },
            { "12_03_00090", "Morio's Mind - Coin on Path Right of Start #48" },
            { "12_03_00091", "Morio's Mind - Coin on Path Right of Start #49" },
            { "12_03_00092", "Morio's Mind - Coin on Path Right of Start #50" },
            { "12_03_00093", "Morio's Mind - Coin on Path Right of Start #51" },
            { "12_03_00094", "Morio's Mind - Coin on Path Right of Start #52" },
            { "12_03_00095", "Morio's Mind - Coin on Path Right of Start #53" },
            { "12_03_00096", "Morio's Mind - Coin on Path Right of Start #54" },
            { "12_03_00097", "Morio's Mind - Coin on Path Right of Start #55" },
            { "12_03_00098", "Morio's Mind - Coin on Path Right of Start #56" },
            { "12_09_00170", "Morio's Mind - Checkpoint on Right Side Path Midway Point" },
            { "12_21_00001", "Morio's Mind - Cheese on Right Side Path Midway Point" },
            { "12_01_00007", "Morio's Mind - Gear - Right Side Path Midway Point" },
            { "12_03_00100", "Morio's Mind - Coin on Right Side Path Midway Point Ramp to Inner Ring #1" },
            { "12_03_00101", "Morio's Mind - Coin on Right Side Path Midway Point Ramp to Inner Ring #2" },
            { "12_03_00153", "Morio's Mind - Coin on Right Side Path Midway Point Ramp to Inner Ring #3" },
            { "12_03_00193", "Morio's Mind - Coin on Right Side Path Midway Point Ramp to Inner Ring #4" },
            { "12_03_00224", "Morio's Mind - Coin on Right Side Path Midway Point Ramp to Inner Ring #5" },
            { "12_03_00242", "Morio's Mind - Coin on Bed Near Right Side Path Midway Point #1" },
            { "12_03_00245", "Morio's Mind - Coin on Bed Near Right Side Path Midway Point #2" },
            { "12_03_00247", "Morio's Mind - Coin on Bed Near Right Side Path Midway Point #3" },
            { "12_03_00168", "Morio's Mind - Coin on Cloud on Right Path After Midway Point #1" },
            { "12_03_00165", "Morio's Mind - Coin on Cloud on Right Path After Midway Point #2" },
            { "12_03_00169", "Morio's Mind - Coin on Cloud on Right Path After Midway Point #3" },
            { "12_03_00173", "Morio's Mind - Coin on Cloud on Right Path After Midway Point #4" },
            { "12_03_00166", "Morio's Mind - Coin on Cloud on Right Path After Midway Point #5" },
            { "12_03_00170", "Morio's Mind - Chest on Cloud on Right Path After Midway Point" },
            { "12_03_00174", "Morio's Mind - Coin on Cloud on Right Path After Midway Point #6" },
            { "12_03_00167", "Morio's Mind - Coin on Cloud on Right Path After Midway Point #7" },
            { "12_03_00171", "Morio's Mind - Coin on Cloud on Right Path After Midway Point #8" },
            { "12_03_00175", "Morio's Mind - Coin on Cloud on Right Path After Midway Point #9" },
            { "12_03_00172", "Morio's Mind - Coin on Cloud on Right Path After Midway Point #10" },
            { "12_03_00209", "Morio's Mind - Coin on Inner Right Lower Cloud Path #1" },
            { "12_03_00208", "Morio's Mind - Coin on Inner Right Lower Cloud Path #2" },
            { "12_03_00207", "Morio's Mind - Coin on Inner Right Lower Cloud Path #3" },
            { "12_03_00206", "Morio's Mind - Coin on Inner Right Lower Cloud Path #4" },
            { "12_03_00205", "Morio's Mind - Coin on Inner Right Lower Cloud Path #5" },
            { "12_03_00204", "Morio's Mind - Coin on Inner Right Lower Cloud Path #6" },
            { "12_03_00203", "Morio's Mind - Coin on Inner Right Lower Cloud Path #7" },
            { "12_03_00202", "Morio's Mind - Coin on Inner Right Lower Cloud Path #8" },
            { "12_03_00201", "Morio's Mind - Coin on Inner Right Lower Cloud Path #9" },
            { "12_03_00199", "Morio's Mind - Coin on Inner Right Lower Cloud Path #10" },
            { "12_03_00198", "Morio's Mind - Coin on Inner Right Lower Cloud Path #11" },
            { "12_03_00197", "Morio's Mind - Coin on Inner Right Lower Cloud Path #12" },
            { "12_03_00196", "Morio's Mind - Coin on Inner Right Lower Cloud Path #13" },
            { "12_03_00195", "Morio's Mind - Coin on Inner Right Lower Cloud Path #14" },
            { "12_03_00194", "Morio's Mind - Chest on Inner Right Lower Cloud Path" },
            { "12_07_00029", "Purchase Heart Hat" },
            { "12_03_00248", "Morio's Mind - Coin on Inner Right Upper Cloud Path #1" },
            { "12_03_00250", "Morio's Mind - Coin on Inner Right Upper Cloud Path #2" },
            { "12_03_00252", "Morio's Mind - Coin on Inner Right Upper Cloud Path #3" },
            { "12_03_00254", "Morio's Mind - Coin on Inner Right Upper Cloud Path #4" },
            { "12_03_00256", "Morio's Mind - Coin on Inner Right Upper Cloud Path #5" },
            { "12_03_00258", "Morio's Mind - Coin on Inner Right Upper Cloud Path #6" },
            { "12_03_00260", "Morio's Mind - Coin on Inner Right Upper Cloud Path #7" },
            { "12_03_00262", "Morio's Mind - Coin on Inner Right Upper Cloud Path #8" },
            { "12_03_00264", "Morio's Mind - Coin on Inner Right Upper Cloud Path #9" },
            { "12_03_00266", "Morio's Mind - Coin on Inner Right Upper Cloud Path #10" },
            { "12_01_00009", "Morio's Mind - Gear - Left of Password" },
            { "12_03_00299", "Morio's Mind - Coin on Beds Left of Password #1" },
            { "12_03_00303", "Morio's Mind - Coin on Beds Left of Password #2" },
            { "12_03_00323", "Morio's Mind - Coin on Beds Left of Password #3" },
            { "12_03_00300", "Morio's Mind - Coin on Beds Left of Password #4" },
            { "12_03_00304", "Morio's Mind - Coin on Beds Left of Password #5" },
            { "12_03_00324", "Morio's Mind - Coin on Beds Left of Password #6" },
            { "12_03_00301", "Morio's Mind - Coin on Beds Left of Password #7" },
            { "12_03_00305", "Morio's Mind - Coin on Beds Left of Password #8" },
            { "12_03_00325", "Morio's Mind - Coin on Beds Left of Password #9" },
            { "12_03_00302", "Morio's Mind - Coin on Beds Left of Password #10" },
            { "12_03_00306", "Morio's Mind - Coin on Beds Left of Password #11" },
            { "12_03_00326", "Morio's Mind - Coin on Beds Left of Password #12" },
            { "12_01_00006", "Morio's Mind - Gear - Behind Laser Walls Above Right Path" },
            { "12_02_00001", "Morio's Mind - Bunny - In Air on Right Path" },
            { "12_02_00002", "Morio's Mind - Bunny - Near Password Platform" },
            { "12_01_00001", "Morio's Mind - Gear - Cloud Above Starting Area" },
            { "12_02_00000", "Morio's Mind - Bunny - Lasagna Behind Starting Area" },
        };

        [Description("Morio's Mind - High Ground Near Start")]
        public static Dictionary<string, string> MoriosMindHighGroundNearStart = new()
        {
            { "12_03_00191", "Morio's Mind - Coin Bag on Left Starting Area Wall #1" },
            { "12_03_00189", "Morio's Mind - Coin Bag on Left Starting Area Wall #2" },
            { "12_03_00188", "Morio's Mind - Coin Bag on Right Starting Area Wall #1" },
            { "12_03_00186", "Morio's Mind - Coin Bag on Right Starting Area Wall #2" },
            { "12_03_00122", "Morio's Mind - Safe on Cloud Near Starting Area" },
        };

        [Description("Morio's Mind - Left Path Higher Ground")]
        public static Dictionary<string, string> MoriosMindLeftPathHigherGround = new()
        {
            { "12_03_00026", "Morio's Mind - Coin on Path Left of Start #11" },
            { "12_03_00027", "Morio's Mind - Coin on Path Left of Start #12" },
            { "12_03_00028", "Morio's Mind - Coin on Path Left of Start #13" },
            { "12_03_00029", "Morio's Mind - Coin on Path Left of Start #14" },
            { "12_03_00030", "Morio's Mind - Coin on Path Left of Start #15" },
            { "12_03_00035", "Morio's Mind - Coin on Path Left of Start #16" },
            { "12_03_00037", "Morio's Mind - Coin on Path Left of Start #17" },
            { "12_03_00039", "Morio's Mind - Coin on Path Left of Start #18" },
            { "12_03_00041", "Morio's Mind - Coin on Path Left of Start #19" },
            { "12_03_00042", "Morio's Mind - Coin on Path Left of Start #20" },
            { "12_03_00211", "Morio's Mind - Coin on Path Left of Start #21" },
            { "12_03_00212", "Morio's Mind - Coin on Path Left of Start #22" },
            { "12_03_00213", "Morio's Mind - Coin on Path Left of Start #23" },
            { "12_03_00214", "Morio's Mind - Coin on Path Left of Start #24" },
            { "12_03_00215", "Morio's Mind - Coin on Path Left of Start #25" },
            { "12_03_00216", "Morio's Mind - Coin on Path Left of Start #26" },
            { "12_03_00217", "Morio's Mind - Coin on Path Left of Start #27" },
            { "12_03_00218", "Morio's Mind - Coin on Path Left of Start #28" },
            { "12_03_00219", "Morio's Mind - Coin on Path Left of Start #29" },
            { "12_03_00220", "Morio's Mind - Coin on Path Left of Start #30" },
            { "12_03_00221", "Morio's Mind - Coin on Path Left of Start #31" },
            { "12_03_00222", "Morio's Mind - Coin on Path Left of Start #32" },
        };

        [Description("Morio's Mind - Left Path Highest Ground")]
        public static Dictionary<string, string> MoriosMindLeftPathHighestGround = new()
        {
            { "12_03_00293", "Morio's Mind - Coin on High Path Left of Start #1" },
            { "12_03_00292", "Morio's Mind - Coin on High Path Left of Start #2" },
            { "12_03_00291", "Morio's Mind - Coin on High Path Left of Start #3" },
            { "12_03_00290", "Morio's Mind - Coin on High Path Left of Start #4" },
            { "12_03_00289", "Morio's Mind - Coin on High Path Left of Start #5" },
            { "12_03_00288", "Morio's Mind - Coin on High Path Left of Start #6" },
            { "12_03_00287", "Morio's Mind - Coin on High Path Left of Start #7" },
            { "12_03_00286", "Morio's Mind - Coin on High Path Left of Start #8" },
            { "12_01_00004", "Morio's Mind - Gear - High Path Left of Start" },
            { "12_01_00003", "Morio's Mind - Gear - On House Above Left Path" },
        };


        [Description("Morio's Mind - Left Path")]
        public static Dictionary<string, string> MoriosMindLeftPath = new()
        {
            { "12_03_00141", "Morio's Mind - Coin on Path Left of Start #33" },
            { "12_03_00142", "Morio's Mind - Coin on Path Left of Start #34" },
            { "12_03_00143", "Morio's Mind - Coin on Path Left of Start #35" },
            { "12_03_00144", "Morio's Mind - Coin on Path Left of Start #36" },
            { "12_03_00145", "Morio's Mind - Coin on Path Left of Start #37" },
            { "12_03_00146", "Morio's Mind - Coin on Path Left of Start #38" },
            { "12_03_00147", "Morio's Mind - Coin on Path Left of Start #39" },
            { "12_03_00148", "Morio's Mind - Coin on Path Left of Start #40" },
            { "12_03_00149", "Morio's Mind - Coin on Path Left of Start #41" },
            { "12_03_00150", "Morio's Mind - Coin on Path Left of Start #42" },
            { "12_09_00285", "Morio's Mind - Checkpoint on Left Side Path Midway Point" },
            { "12_21_00000", "Morio's Mind - Cheese on Left Side Path Midway Point" },
            { "12_01_00005", "Morio's Mind - Gear - Left Side Path Midway Point" },
            { "12_03_00151", "Morio's Mind - Coin on Left Side Path Midway Point Ramp to Inner Ring #1" },
            { "12_03_00192", "Morio's Mind - Coin on Left Side Path Midway Point Ramp to Inner Ring #2" },
            { "12_03_00223", "Morio's Mind - Coin on Left Side Path Midway Point Ramp to Inner Ring #3" },
            { "12_03_00241", "Morio's Mind - Coin on Left Side Path Midway Point Ramp to Inner Ring #4" },
            { "12_03_00244", "Morio's Mind - Coin on Left Side Path Midway Point Ramp to Inner Ring #5" },
            { "12_03_00246", "Morio's Mind - Coin on Bed Near Left Side Path Midway Point #1" },
            { "12_03_00270", "Morio's Mind - Coin on Bed Near Left Side Path Midway Point #2" },
            { "12_03_00272", "Morio's Mind - Coin on Bed Near Left Side Path Midway Point #3" },
            { "12_03_00154", "Morio's Mind - Coin on Cloud on Left Path After Midway Point #1" },
            { "12_03_00157", "Morio's Mind - Coin on Cloud on Left Path After Midway Point #2" },
            { "12_03_00160", "Morio's Mind - Coin on Cloud on Left Path After Midway Point #3" },
            { "12_03_00156", "Morio's Mind - Coin on Cloud on Left Path After Midway Point #4" },
            { "12_03_00163", "Morio's Mind - Coin on Cloud on Left Path After Midway Point #5" },
            { "12_03_00159", "Morio's Mind - Chest on Cloud on Left Path After Midway Point" },
            { "12_03_00155", "Morio's Mind - Coin on Cloud on Left Path After Midway Point #6" },
            { "12_03_00162", "Morio's Mind - Coin on Cloud on Left Path After Midway Point #7" },
            { "12_03_00158", "Morio's Mind - Coin on Cloud on Left Path After Midway Point #8" },
            { "12_03_00161", "Morio's Mind - Coin on Cloud on Left Path After Midway Point #9" },
            { "12_03_00164", "Morio's Mind - Coin on Cloud on Left Path After Midway Point #10" },
            { "12_03_00239", "Morio's Mind - Coin on Inner Left Lower Cloud Path #1" },
            { "12_03_00238", "Morio's Mind - Coin on Inner Left Lower Cloud Path #2" },
            { "12_03_00237", "Morio's Mind - Coin on Inner Left Lower Cloud Path #3" },
            { "12_03_00236", "Morio's Mind - Coin on Inner Left Lower Cloud Path #4" },
            { "12_03_00235", "Morio's Mind - Coin on Inner Left Lower Cloud Path #5" },
            { "12_03_00234", "Morio's Mind - Coin on Inner Left Lower Cloud Path #6" },
            { "12_03_00233", "Morio's Mind - Coin on Inner Left Lower Cloud Path #7" },
            { "12_03_00232", "Morio's Mind - Coin on Inner Left Lower Cloud Path #8" },
            { "12_03_00231", "Morio's Mind - Coin on Inner Left Lower Cloud Path #9" },
            { "12_03_00230", "Morio's Mind - Coin on Inner Left Lower Cloud Path #10" },
            { "12_03_00229", "Morio's Mind - Coin on Inner Left Lower Cloud Path #11" },
            { "12_03_00228", "Morio's Mind - Chest on Inner Left Lower Cloud Path" },
            { "12_07_00028", "Purchase Morio's Brain Hat" },
            { "12_03_00249", "Morio's Mind - Coin on Inner Left Middle Cloud Path #1" },
            { "12_03_00251", "Morio's Mind - Coin on Inner Left Middle Cloud Path #2" },
            { "12_03_00253", "Morio's Mind - Coin on Inner Left Middle Cloud Path #3" },
            { "12_03_00255", "Morio's Mind - Coin on Inner Left Middle Cloud Path #4" },
            { "12_03_00257", "Morio's Mind - Coin on Inner Left Middle Cloud Path #5" },
            { "12_03_00259", "Morio's Mind - Coin on Inner Left Middle Cloud Path #6" },
            { "12_03_00261", "Morio's Mind - Coin on Inner Left Middle Cloud Path #7" },
            { "12_03_00263", "Morio's Mind - Coin on Inner Left Middle Cloud Path #8" },
            { "12_03_00265", "Morio's Mind - Coin on Inner Left Middle Cloud Path #9" },
            { "12_03_00267", "Morio's Mind - Coin on Inner Left Middle Cloud Path #10" },
            { "12_01_00008", "Morio's Mind - Gear - Right of Password" },
            { "12_03_00321", "Morio's Mind - Coin on Cloud Platform Right of Password #1" },
            { "12_03_00320", "Morio's Mind - Coin on Cloud Platform Right of Password #2" },
            { "12_03_00319", "Morio's Mind - Coin on Cloud Platform Right of Password #3" },
            { "12_03_00318", "Morio's Mind - Coin on Cloud Platform Right of Password #4" },
            { "12_03_00317", "Morio's Mind - Coin on Cloud Platform Right of Password #5" },
            { "12_03_00316", "Morio's Mind - Coin on Cloud Platform Right of Password #6" },
            { "12_03_00315", "Morio's Mind - Coin on Cloud Platform Right of Password #7" },
            { "12_03_00314", "Morio's Mind - Coin on Cloud Platform Right of Password #8" },
            { "12_03_00313", "Morio's Mind - Coin on Cloud Platform Right of Password #9" },
            { "12_03_00312", "Morio's Mind - Coin on Cloud Platform Right of Password #10" },
            { "12_03_00311", "Morio's Mind - Coin on Cloud Platform Right of Password #11" },
            { "12_03_00310", "Morio's Mind - Coin on Cloud Platform Right of Password #12" },
            { "12_03_00309", "Morio's Mind - Coin on Cloud Platform Right of Password #13" },
            { "12_03_00308", "Morio's Mind - Coin on Cloud Platform Right of Password #14" },
            { "12_03_00307", "Morio's Mind - Coin on Cloud Platform Right of Password #15" },
        };

        [Description("Morio's Mind - Right Path Highest Ground")]
        public static Dictionary<string, string> MoriosMindRightPathHighestGround = new()
        {
            { "12_03_00276", "Morio's Mind - Coin on Cloud House Platform Above Right Path #1" },
            { "12_03_00275", "Morio's Mind - Coin on Cloud House Platform Above Right Path #2" },
            { "12_03_00274", "Morio's Mind - Coin on Cloud House Platform Above Right Path #3" },
            { "12_03_00279", "Morio's Mind - Coin on Cloud House Platform Above Right Path #4" },
            { "12_01_00002", "Morio's Mind - Gear - Cloud House Platform Above Right Path" },
            { "12_03_00277", "Morio's Mind - Coin on Cloud House Platform Above Right Path #5" },
            { "12_03_00282", "Morio's Mind - Coin on Cloud House Platform Above Right Path #6" },
            { "12_03_00281", "Morio's Mind - Coin on Cloud House Platform Above Right Path #7" },
            { "12_03_00280", "Morio's Mind - Coin on Cloud House Platform Above Right Path #8" },
        };

        [Description("Morio's Mind - Outside Dreaming Entrance")]
        public static Dictionary<string, string> MoriosMindDreamingArea = new()
        {
            { "12_03_00180", "Morio's Mind - Coin Left of Checkpoint Near Dreaming Pipe #1" },
            { "12_03_00179", "Morio's Mind - Coin Left of Checkpoint Near Dreaming Pipe #2" },
            { "12_03_00178", "Morio's Mind - Coin Left of Checkpoint Near Dreaming Pipe #3" },
            { "12_03_00177", "Morio's Mind - Coin Left of Checkpoint Near Dreaming Pipe #4" },
            { "12_03_00176", "Morio's Mind - Coin Left of Checkpoint Near Dreaming Pipe #5" },
            { "12_09_00385", "Morio's Mind - Checkpoint Near Dreaming Pipe" },
            { "12_03_00181", "Morio's Mind - Coin Right of Checkpoint Near Dreaming Pipe #1" },
            { "12_03_00182", "Morio's Mind - Coin Right of Checkpoint Near Dreaming Pipe #2" },
            { "12_03_00183", "Morio's Mind - Coin Right of Checkpoint Near Dreaming Pipe #3" },
            { "12_03_00184", "Morio's Mind - Coin Right of Checkpoint Near Dreaming Pipe #4" },
            { "12_03_00185", "Morio's Mind - Coin Right of Checkpoint Near Dreaming Pipe #5" },
            { "12_01_00011", "Morio's Mind - Gear - On Morio Statue Near Dreaming Pipe" },
            { "12_21_00003", "Morio's Mind - Cheese Near Dreaming Pipe" },
        };

        [Description("Morio's Mind - TVs")]
        public static Dictionary<string, string> MoriosMindTVs = new()
        {
            { "12_03_00294", "Morio's Mind - Coin Bag on TV Stack #1" },
            { "12_03_00296", "Morio's Mind - Coin Bag on TV Stack #2" },
            { "12_03_00295", "Morio's Mind - Safe on TV Stack" },
            { "12_01_00010", "Morio's Mind - Gear - On TVs" },
        };

        [Description("Dreaming")]
        public static Dictionary<string, string> Dreaming = new()
        {
            { "12_03_00330", "Dreaming - Coin Surrounding Gear #1" },
            { "12_03_00329", "Dreaming - Coin Surrounding Gear #2" },
            { "12_03_00328", "Dreaming - Coin Surrounding Gear #3" },
            { "12_03_00333", "Dreaming - Coin Surrounding Gear #4" },
            { "12_03_00331", "Dreaming - Coin Surrounding Gear #5" },
            { "12_03_00336", "Dreaming - Coin Surrounding Gear #6" },
            { "12_03_00335", "Dreaming - Coin Surrounding Gear #7" },
            { "12_03_00334", "Dreaming - Coin Surrounding Gear #8" },
            { "12_01_00012", "Dreaming - Gear" },
        };

        public static Dictionary<string, string> MoriosMindSpecialRules = new()
        {
            { "Morio's Mind - Gear - On Morio Statue Near Dreaming Pipe", "X2/J1" },
            { "Morio's Mind - Bunny - In Air on Right Path", "B1 | X2+J1" },
            { "Morio's Mind - Bunny - Near Password Platform", "X3/B1/J1" },
            { "Morio's Mind - Gear - Behind Laser Walls Above Right Path", "X1/B1 & Lasers/J1/SP2 | X1+B1" },
            { "Morio's Mind - Gear - On TVs", "B1/J1" },
            { "Morio's Mind - Gear - On House Above Left Path", "B2 | X2+B1+J1 & X3/NoLasers" },
            { "Morio's Mind - Gear - Cloud Above Starting Area", "X1+B1 & X2/J1 | B2 & J1/X1 | X2+J2 | X3+J1" },
            { "Morio's Mind - Bunny - Lasagna Behind Starting Area", "X1+B1 & X2/J1 | B2 & J1/X1 | X2+J1" },
        };

        #endregion

        #region Ruined Observatory

        [Description("Observing - Starting Area")]
        public static Dictionary<string, string> ObservingStartingArea = new()
        {
            { "13_03_00011", "Observing - Coin on First Bridge from Start #1" },
            { "13_03_00012", "Observing - Coin on First Bridge from Start #2" },
            { "13_03_00013", "Observing - Coin on First Bridge from Start #3" },
            { "13_03_00014", "Observing - Coin on First Bridge from Start #4" },
            { "13_03_00015", "Observing - Coin on First Bridge from Start #5" },
            { "13_03_00016", "Observing - Coin on First Bridge from Start #6" },
            { "13_03_00017", "Observing - Coin on First Bridge from Start #7" },
            { "13_03_00018", "Observing - Coin on First Bridge from Start #8" },
            { "13_03_00019", "Observing - Coin on First Bridge from Start #9" },
            { "13_03_00020", "Observing - Coin on First Bridge from Start #10" },
            { "13_03_00021", "Observing - Coin on Second Bridge from Start #1" },
            { "13_03_00022", "Observing - Coin on Second Bridge from Start #2" },
            { "13_03_00023", "Observing - Coin on Second Bridge from Start #3" },
            { "13_03_00024", "Observing - Coin on Second Bridge from Start #4" },
            { "13_03_00025", "Observing - Coin on Second Bridge from Start #5" },
            { "13_03_00026", "Observing - Coin on Second Bridge from Start #6" },
            { "13_03_00027", "Observing - Coin on Second Bridge from Start #7" },
            { "13_03_00028", "Observing - Coin on Second Bridge from Start #8" },
            { "13_03_00029", "Observing - Coin on Second Bridge from Start #9" },
            { "13_03_00030", "Observing - Coin on Second Bridge from Start #10" },
            { "13_09_00335", "Observing - Checkpoint Under Arch Near Start" },
            { "13_21_00002", "Observing - Cheese Near Arch Near Start" },
            { "13_03_00289", "Observing - Chest on Lone Tower Near Start" },
            { "13_03_00162", "Observing - Chest on Small Tower Left of Entrance" }
        };

        [Description("Observing - Entry Archway")]
        public static Dictionary<string, string> ObservingEntranceArchway = new()
        {
            { "13_03_00136", "Observing - Coin on Entry Archway #1" },
            { "13_03_00135", "Observing - Coin on Entry Archway #2" },
            { "13_03_00134", "Observing - Coin on Entry Archway #3" },
            { "13_03_00139", "Observing - Coin Bag on Entry Archway #1" },
            { "13_02_00000", "Observing - Bunny - Entry Archway" },
            { "13_03_00137", "Observing - Coin Bag on Entry Archway #2" },
            { "13_03_00142", "Observing - Coin on Entry Archway #4" },
            { "13_03_00141", "Observing - Coin on Entry Archway #5" },
            { "13_03_00140", "Observing - Coin on Entry Archway #6" },
        };

        [Description("Observing - Low Walls")]
        public static Dictionary<string, string> ObservingLowWalls = new()
        {
            { "13_03_00075", "Observing - Coin on Lower Pillar Outside Walls #1" },
            { "13_03_00078", "Observing - Coin on Lower Pillar Outside Walls #2" },
            { "13_03_00077", "Observing - Coin on Lower Pillar Outside Walls #3" },
            { "13_03_00076", "Observing - Coin on Lower Pillar Outside Walls #4" },
            { "13_03_00079", "Observing - Coin on Lower Pillar Outside Walls #5" },
            { "13_03_00091", "Observing - Coin on Higher Pillar Outside Walls #1" },
            { "13_03_00094", "Observing - Coin on Higher Pillar Outside Walls #2" },
            { "13_03_00093", "Observing - Coin Bag on Higher Pillar Outside Walls" },
            { "13_03_00092", "Observing - Coin on Higher Pillar Outside Walls #3" },
            { "13_03_00095", "Observing - Coin on Higher Pillar Outside Walls #4" },
            { "13_03_00149", "Observing - Coin Near Gear on Wall #1" },
            { "13_03_00148", "Observing - Coin Near Gear on Wall #2" },
            { "13_03_00147", "Observing - Coin Near Gear on Wall #3" },
            { "13_01_00000", "Observing - Gear - On Outer Castle Wall" },
            { "13_03_00145", "Observing - Coin Near Gear on Wall #4" },
            { "13_03_00144", "Observing - Coin Near Gear on Wall #5" },
            { "13_03_00143", "Observing - Coin Near Gear on Wall #6" },
            { "13_03_00150", "Observing - Coin on First Wall Segment Right of Gear #1" },
            { "13_03_00152", "Observing - Coin on First Wall Segment Right of Gear #2" },
            { "13_03_00154", "Observing - Coin on First Wall Segment Right of Gear #3" },
            { "13_03_00156", "Observing - Coin on First Wall Segment Right of Gear #4" },
            { "13_03_00158", "Observing - Coin on First Wall Segment Right of Gear #5" },
            { "13_03_00160", "Observing - Coin on First Wall Segment Right of Gear #6" },
            { "13_03_00151", "Observing - Coin on First Wall Segment Left of Gear #1" },
            { "13_03_00153", "Observing - Coin on First Wall Segment Left of Gear #2" },
            { "13_03_00155", "Observing - Coin on First Wall Segment Left of Gear #3" },
            { "13_03_00157", "Observing - Coin on First Wall Segment Left of Gear #4" },
            { "13_03_00159", "Observing - Coin on First Wall Segment Left of Gear #5" },
            { "13_03_00161", "Observing - Coin on First Wall Segment Left of Gear #6" },
            { "13_03_00164", "Observing - Coin on Second Wall Segment Left of Gear #1" },
            { "13_03_00166", "Observing - Coin on Second Wall Segment Left of Gear #2" },
            { "13_03_00168", "Observing - Coin on Second Wall Segment Left of Gear #3" },
            { "13_03_00170", "Observing - Coin on Second Wall Segment Left of Gear #4" },
        };

        [Description("Observing - Wall Section Nearest Rocky Cliff Area")]
        public static Dictionary<string, string> ObservingWallSectionNearCliff = new()
        {
            { "13_03_00173", "Observing - Coin on Wall Section Nearest Rocky Cliff Area #1" },
            { "13_03_00175", "Observing - Coin on Wall Section Nearest Rocky Cliff Area #2" },
            { "13_03_00177", "Observing - Coin on Wall Section Nearest Rocky Cliff Area #3" },
            { "13_03_00179", "Observing - Coin on Wall Section Nearest Rocky Cliff Area #4" },
            { "13_03_00181", "Observing - Coin on Wall Section Nearest Rocky Cliff Area #5" },
            { "13_03_00183", "Observing - Coin on Wall Section Nearest Rocky Cliff Area #6" },
            { "13_03_00185", "Observing - Coin on Wall Section Nearest Rocky Cliff Area #7" },
            { "13_03_00187", "Observing - Coin on Wall Section Nearest Rocky Cliff Area #8" },
            { "13_03_00189", "Observing - Coin on Wall Section Nearest Rocky Cliff Area #9" },
            { "13_03_00191", "Observing - Coin on Wall Section Nearest Rocky Cliff Area #10" },
            { "13_03_00193", "Observing - Coin on Wall Section Nearest Rocky Cliff Area #11" },
        };

        [Description("Observing - Rear Wall Section Near Ocean")]
        public static Dictionary<string, string> ObservingWallSectionNearOcean = new()
        {
            { "13_03_00204", "Observing - Coin on Left Rear Wall Section Near Ocean #1" },
            { "13_03_00205", "Observing - Coin on Left Rear Wall Section Near Ocean #2" },
            { "13_03_00206", "Observing - Coin on Left Rear Wall Section Near Ocean #3" },
            { "13_03_00207", "Observing - Coin on Left Rear Wall Section Near Ocean #4" },
            { "13_03_00208", "Observing - Coin on Left Rear Wall Section Near Ocean #5" },
            { "13_03_00209", "Observing - Coin on Left Rear Wall Section Near Ocean #6" },
            { "13_03_00210", "Observing - Coin on Left Rear Wall Section Near Ocean #7" },
            { "13_03_00211", "Observing - Coin on Left Rear Wall Section Near Ocean #8" },
            { "13_03_00212", "Observing - Coin on Left Rear Wall Section Near Ocean #9" },
            { "13_03_00213", "Observing - Coin on Left Rear Wall Section Near Ocean #10" },
            { "13_03_00214", "Observing - Coin on Left Rear Wall Section Near Ocean #11" },
            { "13_03_00215", "Observing - Coin on Left Rear Wall Section Near Ocean #12" },
        };

        [Description("Observing - Awkwardly Positioned Walls")]
        public static Dictionary<string, string> ObservingAwkwardlyPositionedWalls = new()
        {
            { "13_03_00172", "Observing - Coin on Left Wall by Ocean #1" },
            { "13_03_00174", "Observing - Coin on Left Wall by Ocean #2" },
            { "13_03_00176", "Observing - Coin on Left Wall by Ocean #3" },
            { "13_03_00178", "Observing - Coin on Left Wall by Ocean #4" },
            { "13_03_00180", "Observing - Coin on Left Wall by Ocean #5" },
            { "13_03_00182", "Observing - Coin on Left Wall by Ocean #6" },
            { "13_03_00184", "Observing - Coin on Left Wall by Ocean #7" },
            { "13_03_00186", "Observing - Coin on Left Wall by Ocean #8" },
            { "13_03_00188", "Observing - Coin on Left Wall by Ocean #9" },
            { "13_03_00190", "Observing - Coin on Left Wall by Ocean #10" },
            { "13_03_00192", "Observing - Coin on Left Wall by Ocean #11" },
            { "13_03_00194", "Observing - Coin on Left Wall by Ocean #12" },
            { "13_03_00195", "Observing - Coin on Left Wall by Ocean #13" },
            { "13_03_00196", "Observing - Coin on Left Wall by Ocean #14" },
            { "13_03_00197", "Observing - Coin on Left Wall by Ocean #15" },
            { "13_03_00198", "Observing - Coin on Left Wall by Ocean #16" },
            { "13_03_00199", "Observing - Coin on Left Wall by Ocean #17" },
            { "13_03_00200", "Observing - Coin on Left Wall by Ocean #18" },
            { "13_03_00201", "Observing - Coin on Left Wall by Ocean #19" },
            { "13_03_00202", "Observing - Coin on Left Wall by Ocean #20" },
            { "13_03_00203", "Observing - Coin on Left Wall by Ocean #21" },
            { "13_03_00163", "Observing - Coin on Second Wall Segment Right of Gear #1" },
            { "13_03_00165", "Observing - Coin on Second Wall Segment Right of Gear #2" },
            { "13_03_00167", "Observing - Coin on Second Wall Segment Right of Gear #3" },
            { "13_03_00169", "Observing - Coin on Second Wall Segment Right of Gear #4" },
            { "13_03_00171", "Observing - Coin on Second Wall Segment Right of Gear #5" },
        };

        [Description("Observing - Wall Towers")]
        public static Dictionary<string, string> ObservingWallTowers = new()
        {
            { "13_03_00265", "Observing - Coin Bag on Ocean Wall Tower #1" },
            { "13_03_00266", "Observing - Coin Bag on Ocean Wall Tower #2" },
        };

        [Description("Observing - Inside the Walls")]
        public static Dictionary<string, string> ObservingInsideTheWalls = new()
        {
            { "13_03_00036", "Observing - Coin Inside the Castle Walls #1" },
            { "13_03_00040", "Observing - Coin Inside the Castle Walls #2" },
            { "13_03_00035", "Observing - Coin Inside the Castle Walls #3" },
            { "13_03_00044", "Observing - Coin Inside the Castle Walls #4" },
            { "13_03_00039", "Observing - Coin Inside the Castle Walls #5" },
            { "13_03_00034", "Observing - Coin Inside the Castle Walls #6" },
            { "13_03_00048", "Observing - Coin Inside the Castle Walls #7" },
            { "13_03_00043", "Observing - Coin Inside the Castle Walls #8" },
            { "13_03_00038", "Observing - Coin Inside the Castle Walls #9" },
            { "13_03_00033", "Observing - Coin Inside the Castle Walls #10" },
            { "13_03_00047", "Observing - Coin Inside the Castle Walls #11" },
            { "13_03_00042", "Observing - Coin Inside the Castle Walls #12" },
            { "13_03_00037", "Observing - Coin Inside the Castle Walls #13" },
            { "13_03_00046", "Observing - Coin Inside the Castle Walls #14" },
            { "13_03_00041", "Observing - Coin Inside the Castle Walls #15" },
            { "13_03_00045", "Observing - Coin Inside the Castle Walls #16" },
            { "13_21_00004", "Observing - Cheese Inside the Castle Walls" },
        };

        [Description("Observing - Cliff Outcrop")]
        public static Dictionary<string, string> ObservingCliffOutcrop = new()
        {
            { "13_03_00230", "Observing - Coin in Square on Upper Rocky Cliff Area #1" },
            { "13_03_00229", "Observing - Coin in Square on Upper Rocky Cliff Area #2" },
            { "13_03_00228", "Observing - Coin in Square on Upper Rocky Cliff Area #3" },
            { "13_03_00227", "Observing - Coin in Square on Upper Rocky Cliff Area #4" },
            { "13_03_00226", "Observing - Coin in Square on Upper Rocky Cliff Area #5" },
            { "13_03_00235", "Observing - Coin in Square on Upper Rocky Cliff Area #6" },
            { "13_03_00234", "Observing - Coin in Square on Upper Rocky Cliff Area #7" },
            { "13_03_00233", "Observing - Coin in Square on Upper Rocky Cliff Area #8" },
            { "13_03_00232", "Observing - Coin in Square on Upper Rocky Cliff Area #9" },
            { "13_03_00231", "Observing - Coin in Square on Upper Rocky Cliff Area #10" },
            { "13_03_00241", "Observing - Coin in Square on Upper Rocky Cliff Area #11" },
            { "13_03_00240", "Observing - Coin in Square on Upper Rocky Cliff Area #12" },
            { "13_03_00239", "Observing - Coin in Square on Upper Rocky Cliff Area #13" },
            { "13_03_00238", "Observing - Coin in Square on Upper Rocky Cliff Area #14" },
            { "13_03_00237", "Observing - Coin in Square on Upper Rocky Cliff Area #15" },
            { "13_03_00247", "Observing - Coin in Square on Upper Rocky Cliff Area #16" },
            { "13_03_00246", "Observing - Coin in Square on Upper Rocky Cliff Area #17" },
            { "13_03_00245", "Observing - Coin in Square on Upper Rocky Cliff Area #18" },
            { "13_03_00244", "Observing - Coin in Square on Upper Rocky Cliff Area #19" },
            { "13_03_00243", "Observing - Coin in Square on Upper Rocky Cliff Area #20" },
            { "13_03_00253", "Observing - Coin in Square on Upper Rocky Cliff Area #21" },
            { "13_03_00252", "Observing - Coin in Square on Upper Rocky Cliff Area #22" },
            { "13_03_00251", "Observing - Coin in Square on Upper Rocky Cliff Area #23" },
            { "13_03_00250", "Observing - Coin in Square on Upper Rocky Cliff Area #24" },
            { "13_03_00249", "Observing - Coin in Square on Upper Rocky Cliff Area #25" },
            { "13_03_00236", "Observing - Coin Under Gears on Upper Rocky Cliff Area #1" },
            { "13_03_00242", "Observing - Coin Under Gears on Upper Rocky Cliff Area #2" },
            { "13_03_00248", "Observing - Coin Under Gears on Upper Rocky Cliff Area #3" },
            { "13_03_00254", "Observing - Coin Under Gears on Upper Rocky Cliff Area #4" },
            { "13_03_00255", "Observing - Coin Under Gears on Upper Rocky Cliff Area #5" },
            { "13_03_00262", "Observing - Coin Under Bridge on Upper Rocky Cliff Area #1" },
            { "13_03_00261", "Observing - Coin Under Bridge on Upper Rocky Cliff Area #2" },
            { "13_03_00260", "Observing - Coin Under Bridge on Upper Rocky Cliff Area #3" },
            { "13_03_00259", "Observing - Coin Under Bridge on Upper Rocky Cliff Area #4" },
            { "13_03_00258", "Observing - Coin Under Bridge on Upper Rocky Cliff Area #5" },
            { "13_03_00257", "Observing - Coin Under Bridge on Upper Rocky Cliff Area #6" },
            { "13_03_00256", "Observing - Coin Under Bridge on Upper Rocky Cliff Area #7" },
            { "13_21_00001", "Observing - Cheese Near Ocean on Upper Rocky Cliff Area" },
            { "13_21_00003", "Observing - Cheese Near Castle on Upper Rocky Cliff Area" },
            { "13_03_00263", "Observing - Chest on Gears Behind Castle" },
        };

        [Description("Observing - Flat-Topped Towers Above Cliff Area")]
        public static Dictionary<string, string> ObservingFlatTowersAboveCliffArea = new()
        {
            { "13_03_00340", "Observing - Coin on Tower Above Upper Rocky Cliff Area #1" },
            { "13_03_00343", "Observing - Coin on Tower Above Upper Rocky Cliff Area #2" },
            { "13_03_00341", "Observing - Coin on Tower Above Upper Rocky Cliff Area #3" },
            { "13_03_00344", "Observing - Coin on Tower Above Upper Rocky Cliff Area #4" },
            { "13_03_00300", "Observing - Coin Bag on Wall Flat-Topped Tower" },
        };

        [Description("Observing - Tower Structure Above Cliff Area")]
        public static Dictionary<string, string> ObservingTowerStructureAboveCliffArea = new()
        {
            { "13_01_00001", "Observing - Gear - Tower Above Upper Rocky Cliff Area" },
            { "13_03_00333", "Observing - Coin on Tower Bridge Above Upper Rocky Cliff Area #1" },
            { "13_03_00334", "Observing - Coin on Tower Bridge Above Upper Rocky Cliff Area #2" },
            { "13_03_00335", "Observing - Coin on Tower Bridge Above Upper Rocky Cliff Area #3" },
            { "13_03_00336", "Observing - Coin on Tower Bridge Above Upper Rocky Cliff Area #4" },
            { "13_03_00337", "Observing - Coin on Tower Bridge Above Upper Rocky Cliff Area #5" },
            { "13_03_00338", "Observing - Coin on Tower Bridge Above Upper Rocky Cliff Area #6" },
            { "13_03_00339", "Observing - Coin on Tower Bridge Above Upper Rocky Cliff Area #7" },
            { "13_03_00354", "Observing - Coin on Tower Bridge Below The Green Place Exit Bridge #1" },
            { "13_03_00353", "Observing - Coin on Tower Bridge Below The Green Place Exit Bridge #2" },
            { "13_03_00352", "Observing - Coin on Tower Bridge Below The Green Place Exit Bridge #3" },
            { "13_03_00351", "Observing - Coin on Tower Bridge Below The Green Place Exit Bridge #4" },
            { "13_03_00350", "Observing - Coin on Tower Bridge Below The Green Place Exit Bridge #5" },
            { "13_03_00349", "Observing - Coin on Tower Bridge Below The Green Place Exit Bridge #6" },
            { "13_03_00348", "Observing - Coin on Tower Bridge Below The Green Place Exit Bridge #7" },
            { "13_03_00347", "Observing - Coin on Tower Bridge Below The Green Place Exit Bridge #8" },
            { "13_03_00346", "Observing - Coin on Tower Bridge Below The Green Place Exit Bridge #9" },
            { "13_03_00371", "Observing - Coin on Tower Below The Green Place Exit Brdige #1" },
            { "13_03_00374", "Observing - Coin on Tower Below The Green Place Exit Brdige #2" },
            { "13_03_00373", "Observing - Coin on Tower Below The Green Place Exit Brdige #3" },
            { "13_03_00372", "Observing - Coin on Tower Below The Green Place Exit Brdige #4" },
            { "13_03_00375", "Observing - Coin on Tower Below The Green Place Exit Brdige #5" },
        };

        [Description("Observing - Tower Hat")]
        public static Dictionary<string, string> ObservingTowerHat = new()
        {
            { "13_07_00031", "Purchase Tower Hat" },
        };

        [Description("Observing - The Green Place Exit Platform")]
        public static Dictionary<string, string> ObservingGreenPlaceExitPlatform = new()
        {
            { "13_09_00640", "Observing - Checkpoint Near The Green Place Exit" },
            { "13_03_00419", "Observing - Coin on Bridge Leading From The Green Place Exit #1" },
            { "13_03_00418", "Observing - Coin on Bridge Leading From The Green Place Exit #2" },
            { "13_03_00417", "Observing - Coin on Bridge Leading From The Green Place Exit #3" },
            { "13_03_00416", "Observing - Coin on Bridge Leading From The Green Place Exit #4" },
            { "13_03_00415", "Observing - Coin on Bridge Leading From The Green Place Exit #5" },
            { "13_03_00414", "Observing - Coin on Bridge Leading From The Green Place Exit #6" },
            { "13_03_00413", "Observing - Coin on Bridge Leading From The Green Place Exit #7" },
            { "13_03_00412", "Observing - Coin on Bridge Leading From The Green Place Exit #8" },
            { "13_03_00411", "Observing - Coin on Bridge Leading From The Green Place Exit #9" },
            { "13_03_00410", "Observing - Coin on Bridge Leading From The Green Place Exit #10" },
            { "13_03_00409", "Observing - Coin Bag on Bridge Leading From The Green Place Exit" },
            { "13_03_00376", "Observing - Chest on Wall Tower Behind Castle" },
            { "13_02_00001", "Observing - Bunny - Tower Near The Green Place Exit" },
        };

        [Description("Observing - Towers on The Green Place Exit Platform")]
        public static Dictionary<string, string> ObservingTowersOnTheGreenPlaceExitPlatform = new()
        {
            { "13_03_00454", "Observing - Coin Bag on Tower Above The Green Place Exit Bridge" },
            { "13_03_00456", "Observing - Chest on Tower Above The Green Place Exit Bridge" },
        };

        [Description("Observing - Broken Bridge")]
        public static Dictionary<string, string> ObservingBrokenBridge = new()
        {
            { "13_03_00407", "Observing - Coin on Broken Bridge Towards Telescope #1" },
            { "13_03_00406", "Observing - Coin on Broken Bridge Towards Telescope #2" },
            { "13_03_00405", "Observing - Coin on Broken Bridge Towards Telescope #3" },
            { "13_03_00404", "Observing - Coin on Broken Bridge Towards Telescope #4" },
            { "13_03_00403", "Observing - Coin on Broken Bridge Towards Telescope #5" },
            { "13_03_00402", "Observing - Coin on Broken Bridge Towards Telescope #6" },
            { "13_03_00401", "Observing - Coin on Broken Bridge Towards Telescope #7" },
            { "13_03_00400", "Observing - Coin on Broken Bridge Towards Telescope #8" },
            { "13_03_00399", "Observing - Coin on Broken Bridge Towards Telescope #9" },
            { "13_03_00398", "Observing - Coin on Broken Bridge Towards Telescope #10" },
        };

        [Description("Observing - Telescope Platform")]
        public static Dictionary<string, string> ObservingTelescopePlatform = new()
        {
            { "13_03_00397", "Observing - Coin on Telescope Platform #1" },
            { "13_03_00396", "Observing - Coin on Telescope Platform #2" },
            { "13_03_00395", "Observing - Coin on Telescope Platform #3" },
            { "13_03_00394", "Observing - Coin on Telescope Platform #4" },
            { "13_03_00393", "Observing - Coin on Telescope Platform #5" },
            { "13_03_00392", "Observing - Coin on Telescope Platform #6" },
            { "13_03_00391", "Observing - Coin on Telescope Platform #7" },
            { "13_03_00390", "Observing - Coin on Telescope Platform #8" },
            { "13_03_00389", "Observing - Coin on Telescope Platform #9" },
            { "13_03_00388", "Observing - Coin on Telescope Platform #10" },
            { "13_21_00005", "Observing - Cheese on Telescope Platform" },
            { "13_01_00005", "Observing - Gear - Tower on Telescope Platform" }
        };

        [Description("Observing - Rooftop Area")]
        public static Dictionary<string, string> ObservingRooftopArea = new()
        {
            { "13_01_00003", "Observing - Gear - Small Tower on Side of Castle" },
            { "13_21_00000", "Observing - Cheese on Castle Roof" },
            { "13_03_00442", "Observing - Coin on Castle Roof #1" },
            { "13_03_00443", "Observing - Coin on Castle Roof #2" },
            { "13_03_00444", "Observing - Coin on Castle Roof #3" },
            { "13_03_00445", "Observing - Coin on Castle Roof #4" },
            { "13_03_00446", "Observing - Coin on Castle Roof #5" },
            { "13_03_00447", "Observing - Coin on Castle Roof #6" },
            { "13_03_00448", "Observing - Coin on Castle Roof #7" },
            { "13_03_00449", "Observing - Coin on Castle Roof #8" },
            { "13_03_00450", "Observing - Coin on Castle Roof #9" },
            { "13_03_00451", "Observing - Coin on Castle Roof #10" },
            { "13_03_00452", "Observing - Coin on Castle Roof #11" },
            { "13_03_00431", "Observing - Coin on Castle Roof #12" },
            { "13_03_00432", "Observing - Coin on Castle Roof #13" },
            { "13_03_00433", "Observing - Coin on Castle Roof #14" },
            { "13_03_00434", "Observing - Coin on Castle Roof #15" },
            { "13_03_00435", "Observing - Coin on Castle Roof #16" },
            { "13_03_00436", "Observing - Coin on Castle Roof #17" },
            { "13_03_00437", "Observing - Coin on Castle Roof #18" },
            { "13_03_00438", "Observing - Coin on Castle Roof #19" },
            { "13_03_00439", "Observing - Coin on Castle Roof #20" },
            { "13_03_00440", "Observing - Coin on Castle Roof #21" },
            { "13_03_00441", "Observing - Coin on Castle Roof #22" },
            { "13_03_00420", "Observing - Coin on Castle Roof #23" },
            { "13_03_00421", "Observing - Coin on Castle Roof #24" },
            { "13_03_00422", "Observing - Coin on Castle Roof #25" },
            { "13_03_00423", "Observing - Coin on Castle Roof #26" },
            { "13_03_00424", "Observing - Coin on Castle Roof #27" },
            { "13_03_00425", "Observing - Coin on Castle Roof #28" },
            { "13_03_00426", "Observing - Coin on Castle Roof #29" },
            { "13_03_00427", "Observing - Coin on Castle Roof #30" },
            { "13_03_00428", "Observing - Coin on Castle Roof #31" },
            { "13_03_00429", "Observing - Coin on Castle Roof #32" },
            { "13_03_00430", "Observing - Coin on Castle Roof #33" },
            { "13_01_00002", "Observing - Gear - Side Tower Near The Green Place Exit" },
            { "13_03_00459", "Observing - Coin on Castle Rooftop Tower" },
        };

        [Description("Observing - Castle Rooftop Lower Towers")]
        public static Dictionary<string, string> ObservingCastleRooftopLowerTowers = new()
        {
            { "13_03_00461", "Observing - Coin Bag on Castle Rooftop Tower #1" },
            { "13_03_00460", "Observing - Coin Bag on Castle Rooftop Tower #2" },
        };

        [Description("Observing - Castle Rooftop Upper Towers")]
        public static Dictionary<string, string> ObservingCastleRooftopUpperTowers = new()
        {
            { "13_03_00462", "Observing - Chest on Castle Rooftop Tower" },
            { "13_01_00004", "Observing - Gear - Top of the Castle" },
            { "13_01_00012", "Observing - Gear - Lone Tower in the Sea" },
        };

        [Description("The Green Place - Lower Floors")]
        public static Dictionary<string, string> TheGreenPlaceLowerFloors = new()
        {
            { "13_03_00010", "The Green Place - Coin Bag in Back of Entrance Room #1" },
            { "13_03_00009", "The Green Place - Coin in Back of Entrance Room #1" },
            { "13_03_00008", "The Green Place - Coin in Back of Entrance Room #2" },
            { "13_03_00007", "The Green Place - Coin Bag in Back of Entrance Room #2" },
            { "13_03_00006", "The Green Place - Coin in Back of Entrance Room #3" },
            { "13_03_00005", "The Green Place - Coin in Back of Entrance Room #4" },
            { "13_03_00004", "The Green Place - Coin Bag in Back of Entrance Room #3" },
            { "13_03_00003", "The Green Place - Coin on Ramp to Second Floor #1" },
            { "13_03_00071", "The Green Place - Coin on Ramp to Second Floor #2" },
            { "13_03_00074", "The Green Place - Coin on Ramp to Second Floor #3" },
            { "13_03_00081", "The Green Place - Coin on Ramp to Second Floor #4" },
            { "13_03_00090", "The Green Place - Coin on Ramp to Second Floor #5" },
            { "13_03_00096", "The Green Place - Coin on Ramp to Second Floor #6" },
            { "13_03_00108", "The Green Place - Coin on Ramp to Second Floor #7" },
            { "13_03_00109", "The Green Place - Coin on First Collapsing Platform Bridge #1" },
            { "13_03_00110", "The Green Place - Coin on First Collapsing Platform Bridge #2" },
            { "13_03_00111", "The Green Place - Coin on First Collapsing Platform Bridge #3" },
            { "13_03_00112", "The Green Place - Coin on First Collapsing Platform Bridge #4" },
            { "13_03_00113", "The Green Place - Coin on First Collapsing Platform Bridge #5" },
            { "13_09_00055", "The Green Place - Checkpoint" },
            { "13_03_00114", "The Green Place - Coin on Right Collapsing Platform Bridge After Checkpoint #1" },
            { "13_03_00115", "The Green Place - Coin on Right Collapsing Platform Bridge After Checkpoint #2" },
            { "13_03_00116", "The Green Place - Coin on Right Collapsing Platform Bridge After Checkpoint #3" },
            { "13_03_00117", "The Green Place - Coin on Right Collapsing Platform Bridge After Checkpoint #4" },
            { "13_03_00118", "The Green Place - Coin on Right Collapsing Platform Bridge After Checkpoint #5" },
            { "13_03_00119", "The Green Place - Coin on Right Collapsing Platform Bridge After Checkpoint #6" },
            { "13_03_00120", "The Green Place - Coin on Right Collapsing Platform Bridge After Checkpoint #7" },
            { "13_03_00121", "The Green Place - Coin on Left Collapsing Platform Bridge After Checkpoint #1" },
            { "13_03_00127", "The Green Place - Coin on Left Collapsing Platform Bridge After Checkpoint #2" },
            { "13_03_00128", "The Green Place - Coin on Left Collapsing Platform Bridge After Checkpoint #3" },
            { "13_03_00129", "The Green Place - Coin on Left Collapsing Platform Bridge After Checkpoint #4" },
            { "13_03_00130", "The Green Place - Coin on Left Collapsing Platform Bridge After Checkpoint #5" },
            { "13_03_00131", "The Green Place - Coin on Left Collapsing Platform Bridge After Checkpoint #6" },
            { "13_03_00132", "The Green Place - Coin on Left Collapsing Platform Bridge After Checkpoint #7" },
            { "13_01_00006", "The Green Place - Gear - On Bookcase on Ground Floor" },
        };

        [Description("The Green Place - Ground Floor Left Bookcase")]
        public static Dictionary<string, string> TheGreenPlaceGroundFloorLeftBookcase = new()
        {
            { "13_03_00085", "The Green Place - Coin on Bookcase Left of Entrance #1" },
            { "13_03_00086", "The Green Place - Coin on Bookcase Left of Entrance #2" },
            { "13_03_00087", "The Green Place - Coin on Bookcase Left of Entrance #3" },
            { "13_03_00088", "The Green Place - Coin on Bookcase Left of Entrance #4" },
            { "13_03_00089", "The Green Place - Coin on Bookcase Left of Entrance #5" },
        };

        [Description("The Green Place - Ground Floor Right Bookcases")]
        public static Dictionary<string, string> TheGreenPlaceGroundFloorRightBookcases = new()
        {
            { "13_03_00082", "The Green Place - Chest on Bookcase Right of Entrance" },
            { "13_03_00083", "The Green Place - Coin Bag on Bookcase Right of Entrance #1" },
            { "13_03_00084", "The Green Place - Coin Bag on Bookcase Right of Entrance #2" },
            { "13_03_00100", "The Green Place - Coin on Ground Floor Bookcase Near Ramp #1" },
            { "13_03_00099", "The Green Place - Coin on Ground Floor Bookcase Near Ramp #2" },
            { "13_03_00098", "The Green Place - Coin on Ground Floor Bookcase Near Ramp #3" },
            { "13_03_00103", "The Green Place - Coin on Ground Floor Bookcase Near Ramp #4" },
            { "13_03_00102", "The Green Place - Coin on Ground Floor Bookcase Near Ramp #5" },
            { "13_03_00101", "The Green Place - Coin on Ground Floor Bookcase Near Ramp #6" },
            { "13_03_00106", "The Green Place - Coin on Ground Floor Bookcase Near Ramp #7" },
            { "13_03_00105", "The Green Place - Coin on Ground Floor Bookcase Near Ramp #8" },
            { "13_03_00104", "The Green Place - Coin on Ground Floor Bookcase Near Ramp #9" },
        };

        [Description("The Green Place - Secret Library")]
        public static Dictionary<string, string> TheGreenPlaceSecretLibrary = new()
        {
            { string.Empty, nameof(TheGreenPlaceSecretLibrary) + " - !PLACEHOLDER!" }
        };

        [Description("The Green Place - Secret Library First Bookcase")]
        public static Dictionary<string, string> TheGreenPlaceSecretLibraryFirstBookcase = new()
        {
            { string.Empty, nameof(TheGreenPlaceSecretLibraryFirstBookcase) + " - !PLACEHOLDER!" }
        };

        [Description("The Green Place - Secret Library High Ground")]
        public static Dictionary<string, string> TheGreenPlaceSecretLibraryHighGround = new()
        {
            { string.Empty, nameof(TheGreenPlaceSecretLibraryHighGround) + " - !PLACEHOLDER!" }
        };

        [Description("The Green Place - Middle Floors")]
        public static Dictionary<string, string> TheGreenPlaceMiddleFloors = new()
        {
            { "13_03_00218", "The Green Place - Coin on Middle Floor #1" },
            { "13_03_00219", "The Green Place - Coin on Middle Floor #2" },
            { "13_03_00220", "The Green Place - Coin on Middle Floor #3" },
            { "13_03_00221", "The Green Place - Coin on Middle Floor #4" },
            { "13_03_00222", "The Green Place - Coin on Middle Floor #5" },
            { "13_03_00223", "The Green Place - Coin on Middle Floor #6" },
            { "13_03_00224", "The Green Place - Coin on Middle Floor #7" },
            { "13_03_00225", "The Green Place - Coin on Middle Floor #8" },
            { "13_03_00284", "The Green Place - Coin on Right Collapsing Platform to Top Floor #1" },
            { "13_03_00285", "The Green Place - Coin on Right Collapsing Platform to Top Floor #2" },
            { "13_03_00297", "The Green Place - Coin on Left Collapsing Platform to Top Floor #1" },
            { "13_03_00299", "The Green Place - Coin on Left Collapsing Platform to Top Floor #2" },
        };

        [Description("The Green Place - Middle Floors High Ground")]
        public static Dictionary<string, string> TheGreenPlaceMiddleFloorsHighGround = new()
        {
            { "13_01_00007", "The Green Place - Gear - In the Air in Passageway" },
            { "13_07_00030", "Purchase Moon Globe Hat" },
        };

        [Description("The Green Place - Upper Floors")]
        public static Dictionary<string, string> TheGreenPlaceUpperFloors = new()
        {
            { "13_03_00302", "The Green Place - Coin Left of Upper Floor Globes #1" },
            { "13_03_00307", "The Green Place - Coin Left of Upper Floor Globes #2" },
            { "13_03_00312", "The Green Place - Coin Left of Upper Floor Globes #3" },
            { "13_03_00303", "The Green Place - Coin Left of Upper Floor Globes #4" },
            { "13_03_00308", "The Green Place - Coin Left of Upper Floor Globes #5" },
            { "13_03_00313", "The Green Place - Coin Left of Upper Floor Globes #6" },
            { "13_03_00304", "The Green Place - Coin Left of Upper Floor Globes #7" },
            { "13_03_00309", "The Green Place - Coin Left of Upper Floor Globes #8" },
            { "13_03_00314", "The Green Place - Coin Left of Upper Floor Globes #9" },
            { "13_03_00305", "The Green Place - Coin Left of Upper Floor Globes #10" },
            { "13_03_00310", "The Green Place - Coin Left of Upper Floor Globes #11" },
            { "13_03_00315", "The Green Place - Coin Left of Upper Floor Globes #12" },
            { "13_03_00306", "The Green Place - Coin Left of Upper Floor Globes #13" },
            { "13_03_00311", "The Green Place - Coin Left of Upper Floor Globes #14" },
            { "13_03_00316", "The Green Place - Coin Left of Upper Floor Globes #15" },
            { "13_03_00318", "The Green Place - Coin Right of Upper Floor Globes #1" },
            { "13_03_00323", "The Green Place - Coin Right of Upper Floor Globes #2" },
            { "13_03_00328", "The Green Place - Coin Right of Upper Floor Globes #3" },
            { "13_03_00319", "The Green Place - Coin Right of Upper Floor Globes #4" },
            { "13_03_00324", "The Green Place - Coin Right of Upper Floor Globes #5" },
            { "13_03_00329", "The Green Place - Coin Right of Upper Floor Globes #6" },
            { "13_03_00320", "The Green Place - Coin Right of Upper Floor Globes #7" },
            { "13_03_00325", "The Green Place - Coin Right of Upper Floor Globes #8" },
            { "13_03_00330", "The Green Place - Coin Right of Upper Floor Globes #9" },
            { "13_03_00321", "The Green Place - Coin Right of Upper Floor Globes #10" },
            { "13_03_00326", "The Green Place - Coin Right of Upper Floor Globes #11" },
            { "13_03_00331", "The Green Place - Coin Right of Upper Floor Globes #12" },
            { "13_03_00322", "The Green Place - Coin Right of Upper Floor Globes #13" },
            { "13_03_00327", "The Green Place - Coin Right of Upper Floor Globes #14" },
            { "13_03_00332", "The Green Place - Coin Right of Upper Floor Globes #15" },
            { "13_03_00365", "The Green Place - Coin Leading to Exit #1" },
            { "13_03_00366", "The Green Place - Coin Leading to Exit #2" },
            { "13_03_00367", "The Green Place - Coin Leading to Exit #3" },
            { "13_03_00368", "The Green Place - Coin Leading to Exit #4" },
            { "13_03_00369", "The Green Place - Coin Leading to Exit #5" },
        };

        [Description("The Green Place - Upper Floors High Ground")]
        public static Dictionary<string, string> TheGreenPlaceUpperFloorsHighGround = new()
        {
            { "13_03_00288", "The Green Place - Coin on Bookcase on Middle Floor #1" },
            { "13_03_00287", "The Green Place - Coin Bag on Bookcase on Middle Floor" },
            { "13_03_00286", "The Green Place - Coin on Bookcase on Middle Floor #2" },
            { "13_01_00008", "The Green Place - Gear - On Top of Moon Globe" },
            { "13_03_00384", "The Green Place - Coin on Left Collapsing Plaform Path on Top Floor #1" },
            { "13_03_00383", "The Green Place - Coin on Left Collapsing Plaform Path on Top Floor #2" },
            { "13_03_00382", "The Green Place - Coin on Left Collapsing Plaform Path on Top Floor #3" },
            { "13_03_00386", "The Green Place - Coin Bag on Left Collapsing Plaform Path on Top Floor" },
            { "13_03_00380", "The Green Place - Coin on Right Collapsing Platform Path on Top Floor #1" },
            { "13_03_00379", "The Green Place - Coin on Right Collapsing Platform Path on Top Floor #2" },
            { "13_03_00378", "The Green Place - Coin on Right Collapsing Platform Path on Top Floor #3" },
            { "13_03_00385", "The Green Place - Coin Bag on Right Collapsing Platform Path on Top Floor" },
            { "13_01_00009", "The Green Place - Gear - Ledge on Top Floor" },
        };

        [Description("Rooftops - Starting Area")]
        public static Dictionary<string, string> RooftopsStartingArea = new()
        {
            { "13_09_01775", "Rooftops - Checkpoint Near Start" },
            { "13_02_00002", "Rooftops - Bunny - On Entrance" }
        };

        [Description("Rooftops - Roof in Front of Start")]
        public static Dictionary<string, string> RooftopsRoofInFrontOfStart = new()
        {
            { "13_03_00001", "Rooftops - Coin on Roof in Front of Start #1" },
            { "13_03_00002", "Rooftops - Coin on Roof in Front of Start #2" },
            { "13_03_00070", "Rooftops - Coin on Roof in Front of Start #3" },
            { "13_03_00072", "Rooftops - Coin Bag on Roof in Front of Start" },
        };

        [Description("Rooftops - High Ground")]
        public static Dictionary<string, string> RooftopsHighGround = new()
        {
            { "13_03_00126", "Rooftops - Coin Near Gear on Rectangular Building's Roof #1" },
            { "13_03_00125", "Rooftops - Coin Near Gear on Rectangular Building's Roof #2" },
            { "13_01_00010", "Rooftops - Gear - Rectangular Building's Roof" },
            { "13_03_00123", "Rooftops - Coin Near Gear on Rectangular Building's Roof #3" },
            { "13_03_00122", "Rooftops - Coin Near Gear on Rectangular Building's Roof #4" },
            { "13_03_00296", "Rooftops - Coin Bag on Lone Tower" },
            { "13_03_00301", "Rooftops - Coin on Lone Tower" },
            { "13_03_00364", "Rooftops - Coin on Midway Point Tower" },
            { "13_09_01780", "Rooftops - Checkpoint at Midway Point" },
            { "13_03_00272", "Rooftops - Coin Underneath Midway Checkpoint #1" },
            { "13_03_00273", "Rooftops - Coin Underneath Midway Checkpoint #2" },
            { "13_03_00274", "Rooftops - Coin Underneath Midway Checkpoint #3" },
            { "13_03_00275", "Rooftops - Coin Underneath Midway Checkpoint #4" },
            { "13_03_00276", "Rooftops - Coin Underneath Midway Checkpoint #5" },
            { "13_03_00277", "Rooftops - Coin Underneath Midway Checkpoint #6" },
            { "13_03_00278", "Rooftops - Coin Underneath Midway Checkpoint #7" },
            { "13_03_00279", "Rooftops - Coin Underneath Midway Checkpoint #8" },
            { "13_03_00280", "Rooftops - Coin Underneath Midway Checkpoint #9" },
            { "13_03_00281", "Rooftops - Coin Underneath Midway Checkpoint #10" },
            { "13_03_00282", "Rooftops - Coin Underneath Midway Checkpoint #11" },
            { "13_03_00361", "Rooftops - Coin Between Towers After Checkpoint #1" },
            { "13_03_00362", "Rooftops - Coin Between Towers After Checkpoint #2" },
            { "13_03_00363", "Rooftops - Coin Between Towers After Checkpoint #3" },
            { "13_03_00358", "Rooftops - Coin Between Towers After Checkpoint #4" },
            { "13_03_00360", "Rooftops - Coin Between Towers After Checkpoint #5" },
            { "13_03_00355", "Rooftops - Coin Between Towers After Checkpoint #6" },
            { "13_03_00356", "Rooftops - Coin Between Towers After Checkpoint #7" },
            { "13_03_00357", "Rooftops - Coin Between Towers After Checkpoint #8" },
            { "13_03_00294", "Rooftops - Coin on Higher Flat-Topped Tower After Checkpoint #1" },
            { "13_03_00291", "Rooftops - Coin on Higher Flat-Topped Tower After Checkpoint #2" },
            { "13_03_00292", "Rooftops - Coin Bag on Higher Flat-Topped Tower After Checkpoint" },
            { "13_03_00293", "Rooftops - Coin on Higher Flat-Topped Tower After Checkpoint #3" },
            { "13_03_00290", "Rooftops - Coin on Higher Flat-Topped Tower After Checkpoint #4" },
            { "13_03_00271", "Rooftops - Coin on Lower Flat-Topped Tower After Checkpoint #1" },
            { "13_03_00268", "Rooftops - Coin on Lower Flat-Topped Tower After Checkpoint #2" },
            { "13_03_00269", "Rooftops - Coin on Lower Flat-Topped Tower After Checkpoint #3" },
            { "13_03_00270", "Rooftops - Coin on Lower Flat-Topped Tower After Checkpoint #4" },
            { "13_03_00267", "Rooftops - Coin on Lower Flat-Topped Tower After Checkpoint #5" },
        };

        [Description("Rooftops - Final Collapsing Bridge Area")]
        public static Dictionary<string, string> RooftopsFinalCollapsingBridgeArea = new()
        {
            { "13_03_00050", "Rooftops - Coin on Collapsing Platform Bridge #1" },
            { "13_03_00051", "Rooftops - Coin on Collapsing Platform Bridge #2" },
            { "13_03_00052", "Rooftops - Coin on Collapsing Platform Bridge #3" },
            { "13_03_00053", "Rooftops - Coin on Collapsing Platform Bridge #4" },
            { "13_03_00054", "Rooftops - Coin on Collapsing Platform Bridge #5" },
            { "13_03_00055", "Rooftops - Coin on Collapsing Platform Bridge #6" },
            { "13_03_00056", "Rooftops - Coin on Collapsing Platform Bridge #7" },
            { "13_03_00057", "Rooftops - Coin on Collapsing Platform Bridge #8" },
            { "13_03_00058", "Rooftops - Coin on Collapsing Platform Bridge #9" },
            { "13_03_00059", "Rooftops - Coin on Collapsing Platform Bridge #10" },
            { "13_03_00060", "Rooftops - Coin on Collapsing Platform Bridge #11" },
            { "13_03_00061", "Rooftops - Coin on Collapsing Platform Bridge #12" },
            { "13_03_00062", "Rooftops - Coin on Collapsing Platform Bridge #13" },
            { "13_03_00063", "Rooftops - Coin on Collapsing Platform Bridge #14" },
            { "13_03_00064", "Rooftops - Coin on Collapsing Platform Bridge #15" },
            { "13_03_00065", "Rooftops - Coin on Collapsing Platform Bridge #16" },
            { "13_03_00067", "Rooftops - Coin on Lone Collapsing Platform #1" },
            { "13_03_00068", "Rooftops - Coin on Lone Collapsing Platform #2" },
            { "13_03_00069", "Rooftops - Coin on Lone Collapsing Platform #3" },
            { "13_01_00011", "Rooftops - Gear - Near Collapsing Platforms" },
        };

        public static Dictionary<string, string> RuinedObservatorySpecialRules = new()
        {
            { "Observing - Chest on Lone Tower Near Start", "B1 & X2/GP/J1 | GP+J2" },
            { "Observing - Chest on Small Tower Left of Entrance", "X1 & J1/B1 | GP | X-1+J2" },
            { "Observing - Chest on Gears Behind Castle", $"GP/J1 | X1+B1 | X1 & {{{GetDescription(nameof(ObservingGreenPlaceExitPlatform))}}}" },
            { "Observing - Gear - Side Tower Near The Green Place Exit", "GP/B1/J1" },
            { "Observing - Gear - Tower Above Upper Rocky Cliff Area", "GP/B1/J1" },
            { "Observing - Bunny - Tower Near The Green Place Exit", $"{{{GetDescription(nameof(ObservingCastleRooftopLowerTowers))}}} | X1+GP | X2+J1" },
            { "Observing - Coin on Castle Rooftop Tower", $"{{{GetDescription(nameof(ObservingCastleRooftopLowerTowers))}}} | X1+J2" },
            { "Observing - Gear - Tower on Telescope Platform", "B2 & X1/J1/GP" },
            { "Observing - Chest on Wall Tower Behind Castle", "B1/J1" },
            { "The Green Place - Gear - On Bookcase on Ground Floor", $"GP/J1 | X1+B1 | X2 & {{{GetDescription(nameof(ObservingRooftopArea))}}}" },
            { "Rooftops - Bunny - On Entrance", "B1/GP" },
        };

        #endregion

        #region Tosla HQ

        [Description("Anticipation - Starting Area")]
        public static Dictionary<string, string> AnticipationStartingArea = new()
        {
            { "14_09_00140", "Anticipation - Checkpoint" }
        };

        [Description("Anticipation - Bunny Pillar")]
        public static Dictionary<string, string> AnticipationBunnyPillar = new()
        {
            { "14_03_00046", "Anticipation - Coin Bag on Bunny Pillar #1" },
            { "14_03_00047", "Anticipation - Coin Bag on Bunny Pillar #2" },
            { "14_02_00000", "Anticipation - Bunny - On Pillar" },
            { "14_03_00049", "Anticipation - Coin Bag on Bunny Pillar #3" },
            { "14_03_00050", "Anticipation - Coin Bag on Bunny Pillar #4" },
        };

        [Description("Anticipation - Moon Cutscene Trigger")]
        public static Dictionary<string, string> AnticipationMoonCutsceneTrigger = new()
        {
            { string.Empty, nameof(AnticipationMoonCutsceneTrigger) + " - !PLACEHOLDER!" }
        };

        [Description("Tosla HQ - Starting Area")]
        public static Dictionary<string, string> ToslaHQStartingArea = new()
        {
            { "14_03_00032", "Tosla HQ - Coin on Ramp Near Entrance #1" },
            { "14_03_00031", "Tosla HQ - Coin on Ramp Near Entrance #2" },
            { "14_03_00030", "Tosla HQ - Coin on Ramp Near Entrance #3" },
            { "14_03_00029", "Tosla HQ - Coin on Ramp Near Entrance #4" },
            { "14_03_00028", "Tosla HQ - Coin on Ramp Near Entrance #5" },
            { "14_21_00000", "Tosla HQ - Cheese Under Ramp Near Entrance" },
            { "14_03_00013", "Tosla HQ - Coin Bag Under Catwalk in Room Left of Entrance" },
            { "14_03_00014", "Tosla HQ - Coin Under Catwalk in Room Left of Entrance #1" },
            { "14_03_00015", "Tosla HQ - Coin Under Catwalk in Room Left of Entrance #2" },
            { "14_03_00016", "Tosla HQ - Coin Under Catwalk in Room Left of Entrance #3" },
            { "14_03_00017", "Tosla HQ - Coin Under Catwalk in Room Left of Entrance #4" },
            { "14_03_00018", "Tosla HQ - Coin Under Catwalk in Room Left of Entrance #5" },
            { "14_03_00019", "Tosla HQ - Coin Under Catwalk in Room Left of Entrance #6" },
            { "14_03_00020", "Tosla HQ - Coin Under Catwalk in Room Left of Entrance #7" },
            { "14_03_00021", "Tosla HQ - Coin Under Catwalk in Room Left of Entrance #8" },
            { "14_03_00022", "Tosla HQ - Coin Under Catwalk in Room Left of Entrance #9" },
            { "14_03_00023", "Tosla HQ - Coin Under Catwalk in Room Left of Entrance #10" },
            { "14_03_00024", "Tosla HQ - Coin Under Catwalk in Room Left of Entrance #11" },
            { "14_03_00025", "Tosla HQ - Coin Under Catwalk in Room Left of Entrance #12" },
            { "14_03_00012", "Tosla HQ - Coin Under Catwalk in Room Right of Entrance #1" },
            { "14_03_00011", "Tosla HQ - Coin Under Catwalk in Room Right of Entrance #2" },
            { "14_03_00010", "Tosla HQ - Coin Under Catwalk in Room Right of Entrance #3" },
            { "14_03_00009", "Tosla HQ - Coin Under Catwalk in Room Right of Entrance #4" },
            { "14_03_00008", "Tosla HQ - Coin Under Catwalk in Room Right of Entrance #5" },
            { "14_03_00007", "Tosla HQ - Coin Under Catwalk in Room Right of Entrance #6" },
            { "14_03_00005", "Tosla HQ - Coin Under Catwalk in Room Right of Entrance #7" },
            { "14_03_00004", "Tosla HQ - Coin Under Catwalk in Room Right of Entrance #8" },
            { "14_03_00003", "Tosla HQ - Coin Under Catwalk in Room Right of Entrance #9" },
            { "14_03_00002", "Tosla HQ - Coin Under Catwalk in Room Right of Entrance #10" },
            { "14_03_00001", "Tosla HQ - Coin Under Catwalk in Room Right of Entrance #11" },
            { "14_03_00000", "Tosla HQ - Coin Under Catwalk in Room Right of Entrance #12" },
            { "14_03_00006", "Tosla HQ - Coin Bag Under Catwalk in Room Right of Entrance" },
        };

        [Description("Tosla HQ - Back Catwalk Above Starting Area")]
        public static Dictionary<string, string> ToslaHQBackCatwalkAboveStartingArea = new()
        {
            { "14_03_00094", "Tosla HQ - Coin on Back Catwalk in Entrance Room #1" },
            { "14_03_00092", "Tosla HQ - Coin on Back Catwalk in Entrance Room #2" },
            { "14_03_00090", "Tosla HQ - Coin on Back Catwalk in Entrance Room #3" },
            { "14_03_00088", "Tosla HQ - Coin on Back Catwalk in Entrance Room #4" },
            { "14_03_00086", "Tosla HQ - Coin on Back Catwalk in Entrance Room #5" },
            { "14_03_00084", "Tosla HQ - Coin on Back Catwalk in Entrance Room #6" },
            { "14_03_00082", "Tosla HQ - Coin on Back Catwalk in Entrance Room #7" },
            { "14_03_00080", "Tosla HQ - Coin on Back Catwalk in Entrance Room #8" },
            { "14_03_00078", "Tosla HQ - Coin on Back Catwalk in Entrance Room #9" },
            { "14_03_00076", "Tosla HQ - Coin on Back Catwalk in Entrance Room #10" },
            { "14_03_00074", "Tosla HQ - Coin on Back Catwalk in Entrance Room #11" },
        };

        [Description("Tosla HQ - Front Catwalks Above Starting Area")]
        public static Dictionary<string, string> ToslaHQFrontCatwalksAboveStartingArea = new()
        {
            { "14_03_00120", "Tosla HQ - Coin on Center Catwalk in Entrance Room #1" },
            { "14_03_00119", "Tosla HQ - Coin on Center Catwalk in Entrance Room #2" },
            { "14_03_00118", "Tosla HQ - Coin on Center Catwalk in Entrance Room #3" },
            { "14_03_00117", "Tosla HQ - Coin on Center Catwalk in Entrance Room #4" },
            { "14_03_00116", "Tosla HQ - Coin on Center Catwalk in Entrance Room #5" },
            { "14_03_00115", "Tosla HQ - Coin Bag on Center Catwalk in Entrance Room" },
            { "14_03_00114", "Tosla HQ - Coin on Center Catwalk in Entrance Room #6" },
            { "14_03_00113", "Tosla HQ - Coin on Center Catwalk in Entrance Room #7" },
            { "14_03_00112", "Tosla HQ - Coin on Center Catwalk in Entrance Room #8" },
            { "14_03_00111", "Tosla HQ - Coin on Center Catwalk in Entrance Room #9" },
            { "14_03_00110", "Tosla HQ - Coin on Center Catwalk in Entrance Room #10" },
            { "14_03_00095", "Tosla HQ - Coin on Front Catwalk in Entrance Room #1" },
            { "14_03_00093", "Tosla HQ - Coin on Front Catwalk in Entrance Room #2" },
            { "14_03_00091", "Tosla HQ - Coin on Front Catwalk in Entrance Room #3" },
            { "14_03_00089", "Tosla HQ - Coin on Front Catwalk in Entrance Room #4" },
            { "14_03_00087", "Tosla HQ - Coin on Front Catwalk in Entrance Room #5" },
            { "14_01_00000", "Tosla HQ - Gear - Catwalk in Entrance Room" },
            { "14_03_00083", "Tosla HQ - Coin on Front Catwalk in Entrance Room #6" },
            { "14_03_00081", "Tosla HQ - Coin on Front Catwalk in Entrance Room #7" },
            { "14_03_00079", "Tosla HQ - Coin on Front Catwalk in Entrance Room #8" },
            { "14_03_00077", "Tosla HQ - Coin on Front Catwalk in Entrance Room #9" },
            { "14_03_00075", "Tosla HQ - Coin on Front Catwalk in Entrance Room #10" },
        };

        [Description("Tosla HQ - Lower Catwalks in Room Left of Entrance")]
        public static Dictionary<string, string> ToslaHQLowerCatwalksInRoomLeftOfEntrance = new()
        {
            { "14_03_00045", "Tosla HQ - Coin on Lower Spiky Catwalk in Room Left of Entrance #1" },
            { "14_03_00044", "Tosla HQ - Coin on Lower Spiky Catwalk in Room Left of Entrance #2" },
            { "14_03_00043", "Tosla HQ - Coin on Lower Spiky Catwalk in Room Left of Entrance #3" },
            { "14_03_00042", "Tosla HQ - Coin on Lower Spiky Catwalk in Room Left of Entrance #4" },
            { "14_03_00041", "Tosla HQ - Coin on Lower Spiky Catwalk in Room Left of Entrance #5" },
            { "14_03_00040", "Tosla HQ - Coin on Lower Spiky Catwalk in Room Left of Entrance #6" },
            { "14_03_00039", "Tosla HQ - Coin on Lower Spiky Catwalk in Room Left of Entrance #7" },
            { "14_03_00038", "Tosla HQ - Coin on Lower Spiky Catwalk in Room Left of Entrance #8" },
            { "14_03_00037", "Tosla HQ - Coin on Lower Spiky Catwalk in Room Left of Entrance #9" },
            { "14_03_00036", "Tosla HQ - Coin on Lower Spiky Catwalk in Room Left of Entrance #10" },
            { "14_03_00035", "Tosla HQ - Coin on Lower Spiky Catwalk in Room Left of Entrance #11" },
            { "14_03_00034", "Tosla HQ - Coin on Lower Spiky Catwalk in Room Left of Entrance #12" },
            { "14_03_00033", "Tosla HQ - Coin Bag on Lower Spiky Catwalk in Room Left of Entrance" },
        };

        [Description("Tosla HQ - Upper Catwalks in Room Left of Entrance")]
        public static Dictionary<string, string> ToslaHQUpperCatwalksInRoomLeftOfEntrance = new()
        {
            { "14_03_00096", "Tosla HQ - Coin on Upper Spiky Catwalk in Room Left of Entrance #1" },
            { "14_03_00097", "Tosla HQ - Coin on Upper Spiky Catwalk in Room Left of Entrance #2" },
            { "14_03_00098", "Tosla HQ - Coin on Upper Spiky Catwalk in Room Left of Entrance #3" },
            { "14_03_00099", "Tosla HQ - Coin on Upper Spiky Catwalk in Room Left of Entrance #4" },
            { "14_03_00100", "Tosla HQ - Coin on Upper Spiky Catwalk in Room Left of Entrance #5" },
            { "14_01_00001", "Tosla HQ - Gear - On Spiky Catwalk in Room Left of Entrance" },
            { "14_03_00102", "Tosla HQ - Coin on Upper Spiky Catwalk in Room Left of Entrance #6" },
            { "14_03_00103", "Tosla HQ - Coin on Upper Spiky Catwalk in Room Left of Entrance #7" },
            { "14_03_00104", "Tosla HQ - Coin on Upper Spiky Catwalk in Room Left of Entrance #8" },
            { "14_03_00105", "Tosla HQ - Coin on Upper Spiky Catwalk in Room Left of Entrance #9" },
            { "14_03_00106", "Tosla HQ - Coin on Upper Spiky Catwalk in Room Left of Entrance #10" },
        };

        [Description("Tosla HQ - High Ground in Room Right of Entrance")]
        public static Dictionary<string, string> ToslaHQHighGroundInRoomRightOfEntrance = new()
        {
            { "14_03_00060", "Tosla HQ - Coin on Ledge in Room Right of Entrance #1" },
            { "14_03_00061", "Tosla HQ - Coin on Ledge in Room Right of Entrance #2" },
            { "14_03_00062", "Tosla HQ - Coin on Ledge in Room Right of Entrance #3" },
            { "14_03_00063", "Tosla HQ - Coin on Ledge in Room Right of Entrance #4" },
            { "14_03_00064", "Tosla HQ - Coin on Ledge in Room Right of Entrance #5" },
            { "14_03_00065", "Tosla HQ - Coin on Ledge in Room Right of Entrance #6" },
            { "14_01_00002", "Tosla HQ - Gear - Ledge in Room Right of Entrance" },
            { "14_03_00067", "Tosla HQ - Coin on Ledge in Room Right of Entrance #7" },
            { "14_03_00068", "Tosla HQ - Coin on Ledge in Room Right of Entrance #8" },
            { "14_03_00069", "Tosla HQ - Coin on Ledge in Room Right of Entrance #9" },
            { "14_03_00070", "Tosla HQ - Coin on Ledge in Room Right of Entrance #10" },
            { "14_03_00071", "Tosla HQ - Coin on Ledge in Room Right of Entrance #11" },
            { "14_03_00072", "Tosla HQ - Coin on Ledge in Room Right of Entrance #12" },
        };

        #endregion

        #region The Moon

        [Description("Moon - Starting Area")]
        public static Dictionary<string, string> MoonStartingArea = new()
        {
            { "15_09_01405", "Moon - Checkpoint Near Start" },
            { "15_03_00028", "Moon - Coin in Crater Right of Start #1" },
            { "15_03_00025", "Moon - Coin in Crater Right of Start #2" },
            { "15_03_00026", "Moon - Coin in Crater Right of Start #3" },
            { "15_03_00027", "Moon - Coin in Crater Right of Start #4" },
            { "15_03_00022", "Moon - Coin in Crater Right of Start #5" },
            { "15_03_00023", "Moon - Coin Bag in Crater Right of Start" },
            { "15_03_00024", "Moon - Coin in Crater Right of Start #6" },
            { "15_03_00019", "Moon - Coin in Crater Right of Start #7" },
            { "15_03_00020", "Moon - Coin in Crater Right of Start #8" },
            { "15_03_00021", "Moon - Coin in Crater Right of Start #9" },
            { "15_03_00018", "Moon - Coin in Crater Right of Start #10" },
            { "15_03_00002", "Moon - Coin in Crater in Front of Start #1" },
            { "15_03_00003", "Moon - Coin in Crater in Front of Start #2" },
            { "15_03_00004", "Moon - Coin in Crater in Front of Start #3" },
            { "15_03_00005", "Moon - Coin in Crater in Front of Start #4" },
            { "15_03_00006", "Moon - Coin in Crater in Front of Start #5" },
            { "15_03_00007", "Moon - Coin in Crater in Front of Start #6" },
            { "15_03_00008", "Moon - Coin in Crater in Front of Start #7" },
            { "15_03_00009", "Moon - Coin Bag in Crater in Front of Start" },
            { "15_03_00016", "Moon - Coin in Crater in Front of Start #8" },
            { "15_03_00015", "Moon - Coin in Crater in Front of Start #9" },
            { "15_03_00014", "Moon - Coin in Crater in Front of Start #10" },
            { "15_03_00013", "Moon - Coin in Crater in Front of Start #11" },
            { "15_03_00012", "Moon - Coin in Crater in Front of Start #12" },
            { "15_03_00011", "Moon - Coin in Crater in Front of Start #13" },
            { "15_03_00010", "Moon - Coin in Crater in Front of Start #14" },
            { "15_03_00000", "Moon - Coin in Crater in Front of Start #15" },
            { "15_03_00001", "Moon - Coin in Crater in Front of Start #16" },
            { "15_21_00004", "Moon - Cheese in Crater in Front of Start" },
        };

        #endregion

        #region Mosk's Rocket

        [Description("Mosk's Rocket - Starting Area")]
        public static Dictionary<string, string> RocketStartingArea = new()
        {
            { "16_21_00004", "Mosk's Rocket - Cheese Near Welcoming Climbs Portal" },
            { "16_03_00225", "Mosk's Rocket - Coin Bag Between Lab Memories and Bomb-it Portals" },
            { "16_03_00224", "Mosk's Rocket - Coin Between Lab Memories and Bomb-it Portals #1" },
            { "16_03_00223", "Mosk's Rocket - Coin Between Lab Memories and Bomb-it Portals #2" },
            { "16_03_00222", "Mosk's Rocket - Coin Between Lab Memories and Bomb-it Portals #3" },
            { "16_03_00221", "Mosk's Rocket - Coin Between Lab Memories and Bomb-it Portals #4" },
            { "16_03_00220", "Mosk's Rocket - Coin Between Lab Memories and Bomb-it Portals #5" },
            { "16_03_00219", "Mosk's Rocket - Coin Between Lab Memories and Bomb-it Portals #6" },
            { "16_03_00218", "Mosk's Rocket - Coin Between Lab Memories and Bomb-it Portals #7" },
            { "16_03_00217", "Mosk's Rocket - Coin Between Lab Memories and Bomb-it Portals #8" },
            { "16_03_00216", "Mosk's Rocket - Coin Between Lab Memories and Bomb-it Portals #9" },
        };

        [Description("Mosk's Rocket - Bombeach/Arcade Panik/Pizza Time Area")]
        public static Dictionary<string, string> RocketBombeachArcadePizzaArea = new()
        {
            { "16_21_00003", "Mosk's Rocket - Cheese Near Buttons Smashing Portal" },
        };

        [Description("Mosk's Rocket - Tosla's Offices Area")]
        public static Dictionary<string, string> RocketToslaOfficesArea = new()
        {
            { "16_03_00338", "Mosk's Rocket - Coin Near Stealthy Portal #1" },
            { "16_03_00339", "Mosk's Rocket - Coin Near Stealthy Portal #2" },
            { "16_03_00340", "Mosk's Rocket - Coin Near Stealthy Portal #3" },
            { "16_03_00341", "Mosk's Rocket - Coin Bag Near Stealthy Portal" },
        };

        [Description("Mosk's Rocket - Gym Gears Area")]
        public static Dictionary<string, string> RocketGymGearsArea = new()
        {
            { "16_03_00334", "Mosk's Rocket - Coin Near Podium Portal #1" },
            { "16_03_00335", "Mosk's Rocket - Coin Near Podium Portal #2" },
            { "16_03_00336", "Mosk's Rocket - Coin Near Podium Portal #3" },
            { "16_03_00337", "Mosk's Rocket - Coin Bag Near Podium Portal" },
        };

        [Description("Mosk's Rocket - Flushed Away Area")]
        public static Dictionary<string, string> RocketFlushedArea = new()
        {
            { "16_03_00353", "Mosk's Rocket - Coin Near Smelly Slimes Portal #1" },
            { "16_03_00352", "Mosk's Rocket - Coin Near Smelly Slimes Portal #2" },
            { "16_03_00351", "Mosk's Rocket - Coin Near Smelly Slimes Portal #3" },
            { "16_03_00350", "Mosk's Rocket - Coin Near Smelly Slimes Portal #4" },
            { "16_03_00349", "Mosk's Rocket - Coin Near Smelly Slimes Portal #5" },
            { "16_21_00001", "Mosk's Rocket - Cheese Under Homing Beacons" }
        };

        [Description("Mosk's Rocket - Fecal Matters Area")]
        public static Dictionary<string, string> RocketFecalArea = new()
        {
            { string.Empty, nameof(RocketFecalArea) + " - !PLACEHOLDER!" },
        };

        [Description("Mosk's Rocket - Maurizio's City/Crash Test Industries/Morio's Mind Area")]
        public static Dictionary<string, string> RocketCityCrashMindArea = new()
        {
            { "16_21_00002", "Mosk's Rocket - Cheese Near Conveyor Belts Portal" },
        };

        [Description("Mosk's Rocket - Golden Propeller")]
        public static Dictionary<string, string> RocketGoldenPropeller = new()
        {
            { string.Empty, nameof(RocketGoldenPropeller) + " - !PLACEHOLDER!" },
        };

        [Description("Mosk's Rocket - Coins Leading to Final Floor")]
        public static Dictionary<string, string> RocketCoinsToFinalFloor = new()
        {
            { "16_03_00404", "Mosk's Rocket - Coin on Steps to Final Floor #1" },
            { "16_03_00426", "Mosk's Rocket - Coin on Steps to Final Floor #2" },
            { "16_03_00427", "Mosk's Rocket - Coin on Steps to Final Floor #3" },
            { "16_03_00428", "Mosk's Rocket - Coin on Steps to Final Floor #4" },
            { "16_03_00429", "Mosk's Rocket - Coin on Steps to Final Floor #5" },
        };

        [Description("Mosk's Rocket - Tosla HQ Area")]
        public static Dictionary<string, string> RocketToslaHQArea = new()
        {
            { "16_03_00430", "Mosk's Rocket - Coin Bag on Steps to Final Floor" },
        };

        [Description("Mosk's Rocket - Final Floor Cheese")]
        public static Dictionary<string, string> RocketFinalFloorCheese = new()
        {
            { "16_21_00000", "Mosk's Rocket - Cheese Near Top of Rocket" },
        };

        [Description("Mosk's Rocket - Moon Area")]
        public static Dictionary<string, string> RocketMoonArea = new()
        {
            { string.Empty, nameof(RocketMoonArea) + " - !PLACEHOLDER!" },
        };

        [Description("Lab Memories - Starting Area")]
        public static Dictionary<string, string> LabMemoriesStartingArea = new()
        {
            { "16_09_01925", "Lab Memories - Checkpoint" },
        };

        [Description("Lab Memories - First Step")]
        public static Dictionary<string, string> LabMemoriesFirstStep = new()
        {
            { "16_03_00157", "Lab Memories - Coin on Spiky Steps #1" },
            { "16_03_00158", "Lab Memories - Coin on Spiky Steps #2" },
            { "16_03_00159", "Lab Memories - Coin on Spiky Steps #3" },
            { "16_03_00162", "Lab Memories - Coin on Spiky Steps #4" },
            { "16_03_00164", "Lab Memories - Coin Bag on Spiky Steps #1" },
            { "16_03_00167", "Lab Memories - Coin on Spiky Steps #5" },
            { "16_03_00166", "Lab Memories - Coin on Spiky Steps #6" },
            { "16_03_00165", "Lab Memories - Coin on Spiky Steps #7" },
            { "16_03_00199", "Lab Memories - Coin on Spiky Steps #8" },
            { "16_03_00226", "Lab Memories - Coin on Spiky Steps #9" },
            { "16_03_00246", "Lab Memories - Coin on Spiky Steps #10" },
        };

        [Description("Lab Memories - High Ground")]
        public static Dictionary<string, string> LabMemoriesHighGround = new()
        {
            { "16_03_00268", "Lab Memories - Coin Bag on Spiky Steps #2" },
            { "16_03_00290", "Lab Memories - Coin on Spiky Steps #11" },
            { "16_03_00292", "Lab Memories - Coin on Spiky Steps #12" },
            { "16_03_00309", "Lab Memories - Coin on Spiky Steps #13" },
            { "16_03_00308", "Lab Memories - Coin on Spiky Steps #14" },
            { "16_03_00307", "Lab Memories - Coin Bag on Spiky Steps #3" },
            { "16_03_00281", "Lab Memories - Coin Surrounding First Gear #1" },
            { "16_03_00278", "Lab Memories - Coin Bag Surrounding First Gear #1" },
            { "16_03_00282", "Lab Memories - Coin Surrounding First Gear #2" },
            { "16_03_00286", "Lab Memories - Coin Bag Surrounding First Gear #2" },
            { "16_03_00277", "Lab Memories - Coin Surrounding First Gear #3" },
            { "16_03_00279", "Lab Memories - Coin Surrounding First Gear #4" },
            { "16_01_00000", "Lab Memories - Gear - First Gear" },
            { "16_03_00287", "Lab Memories - Coin Surrounding First Gear #5" },
            { "16_03_00289", "Lab Memories - Coin Surrounding First Gear #6" },
            { "16_03_00280", "Lab Memories - Coin Bag Surrounding First Gear #3" },
            { "16_03_00284", "Lab Memories - Coin Surrounding First Gear #7" },
            { "16_03_00288", "Lab Memories - Coin Bag Surrounding First Gear #4" },
            { "16_03_00285", "Lab Memories - Coin Surrounding First Gear #8" },

            { "16_03_00314", "Lab Memories - Coin on First Island Towards Second Gear #1" },
            { "16_03_00313", "Lab Memories - Coin on First Island Towards Second Gear #2" },
            { "16_03_00312", "Lab Memories - Coin on First Island Towards Second Gear #3" },
            { "16_03_00317", "Lab Memories - Coin on First Island Towards Second Gear #4" },
            { "16_03_00316", "Lab Memories - Coin Bag on First Island Towards Second Gear" },
            { "16_03_00315", "Lab Memories - Coin on First Island Towards Second Gear #5" },
            { "16_03_00320", "Lab Memories - Coin on First Island Towards Second Gear #6" },
            { "16_03_00319", "Lab Memories - Coin on First Island Towards Second Gear #7" },
            { "16_03_00318", "Lab Memories - Coin on First Island Towards Second Gear #8" },
            { "16_03_00321", "Lab Memories - Coin Bag on Second Island Towards Second Gear" },
            { "16_03_00324", "Lab Memories - Coin by Second Gear" },
            { "16_03_00323", "Lab Memories - Coin Bag by Second Gear" },
            { "16_01_00001", "Lab Memories - Gear - Second Gear" },

            { "16_07_00049", "Purchase Prototype Taxi Skin"}
        };

        [Description("Welcoming Climbs - Starting Area")]
        public static Dictionary<string, string> WelcomingClimbsStartingArea = new()
        {
            { "16_09_01600", "Welcoming Climbs - Checkpoint" },
            { "16_03_00118", "Welcoming Climbs - Coin on Left Side of Starting Platform #1" },
            { "16_03_00120", "Welcoming Climbs - Coin on Left Side of Starting Platform #2" },
            { "16_03_00122", "Welcoming Climbs - Coin on Left Side of Starting Platform #3" },
            { "16_03_00124", "Welcoming Climbs - Coin on Left Side of Starting Platform #4" },
            { "16_03_00126", "Welcoming Climbs - Coin Bag on Left Side of Starting Platform" },
            { "16_03_00117", "Welcoming Climbs - Coin on Right Side of Starting Platform #1" },
            { "16_03_00119", "Welcoming Climbs - Coin on Right Side of Starting Platform #2" },
            { "16_03_00121", "Welcoming Climbs - Coin on Right Side of Starting Platform #3" },
            { "16_03_00123", "Welcoming Climbs - Coin on Right Side of Starting Platform #4" },
            { "16_03_00125", "Welcoming Climbs - Coin Bag on Right Side of Starting Platform" },
            { "16_03_00127", "Welcoming Climbs - Coin on Front Side of Starting Platform #1" },
            { "16_03_00128", "Welcoming Climbs - Coin on Front Side of Starting Platform #2" },
            { "16_03_00129", "Welcoming Climbs - Coin on Front Side of Starting Platform #3" },
            { "16_03_00130", "Welcoming Climbs - Coin Bag on Front Side of Starting Platform" },
        };

        [Description("Welcoming Climbs - First Gear Area")]
        public static Dictionary<string, string> WelcomingClimbsFirstGearArea = new()
        {
            { "16_03_00408", "Welcoming Climbs - Chest at Halfway Point #1" },
            { "16_01_00002", "Welcoming Climbs - Gear - Halfway Point" },
            { "16_03_00406", "Welcoming Climbs - Chest at Halfway Point #2" },
            { "16_07_00039", "Purchase Dentures Hat" },
        };

        [Description("Welcoming Climbs - Second Gear Area")]
        public static Dictionary<string, string> WelcomingClimbsSecondGearArea = new()
        {
            { "16_03_00434", "Welcoming Climbs - Coin at Highest Point #1" },
            { "16_03_00433", "Welcoming Climbs - Coin at Highest Point #2" },
            { "16_03_00432", "Welcoming Climbs - Coin at Highest Point #3" },
            { "16_03_00437", "Welcoming Climbs - Coin Bag at Highest Point #1" },
            { "16_01_00003", "Welcoming Climbs - Gear - Highest Point" },
            { "16_03_00435", "Welcoming Climbs - Coin Bag at Highest Point #2" },
            { "16_03_00440", "Welcoming Climbs - Coin at Highest Point #4" },
            { "16_03_00439", "Welcoming Climbs - Coin at Highest Point #5" },
            { "16_03_00438", "Welcoming Climbs - Coin at Highest Point #6" },
        };

        [Description("Bomb-it - Starting Area")]
        public static Dictionary<string, string> BombitStartingArea = new()
        {
            { "16_09_01270", "Bomb-it - Checkpoint" },
        };

        [Description("Bomb-it - Outer Area")]
        public static Dictionary<string, string> BombitOuterArea = new()
        {
            { "16_03_00066", "Bomb-it - Coin Near Houses #1" },
            { "16_03_00067", "Bomb-it - Coin Near Houses #2" },
            { "16_03_00064", "Bomb-it - Coin Near Houses #3" },
            { "16_03_00065", "Bomb-it - Coin Near Houses #4" },
            { "16_03_00062", "Bomb-it - Coin Near Houses #5" },
            { "16_03_00063", "Bomb-it - Coin Near Houses #6" },
            { "16_03_00060", "Bomb-it - Coin Near Houses #7" },
            { "16_03_00061", "Bomb-it - Coin Near Houses #8" },
            { "16_03_00058", "Bomb-it - Coin Near Houses #9" },
            { "16_03_00059", "Bomb-it - Coin Near Houses #10" },
            { "16_03_00056", "Bomb-it - Coin Bag Near Houses #1" },
            { "16_03_00057", "Bomb-it - Coin Bag Near Houses #2" },
            { "16_01_00004", "Bomb-it - Gear - Bomb Car Obstacle Course" },
            { "16_01_00005", "Bomb-it - Gear - Bomb Car Ramps" },
            { "16_07_00040", "Purchase Mushroom Cloud Hat" },
        };

        [Description("Buttons Smashing - Starting Area")]
        public static Dictionary<string, string> ButtonsSmashingStartingArea = new()
        {
            { "16_09_00470", "Buttons Smashing - Checkpoint" },
        };

        [Description("Buttons Smashing - Buttons")]
        public static Dictionary<string, string> ButtonsSmashingButtons = new()
        {
            { "16_03_00163", "Buttons Smashing - Coin on Button #1" },
            { "16_03_00174", "Buttons Smashing - Coin on Button #2" },
            { "16_03_00201", "Buttons Smashing - Coin on Button #3" },
            { "16_03_00228", "Buttons Smashing - Coin on Button #4" },
            { "16_03_00247", "Buttons Smashing - Coin Bag on Button #1" },
            { "16_03_00248", "Buttons Smashing - Coin on Button #5" },
            { "16_03_00270", "Buttons Smashing - Coin on Button #6" },
            { "16_03_00271", "Buttons Smashing - Coin on Button #7" },
            { "16_03_00291", "Buttons Smashing - Coin on Button #8" },
            { "16_03_00293", "Buttons Smashing - Coin Bag on Button #2" },
            { "16_03_00294", "Buttons Smashing - Coin on Button #9" },
            { "16_03_00310", "Buttons Smashing - Coin on Button #10" },
            { "16_03_00311", "Buttons Smashing - Coin on Button #11" },
            { "16_03_00325", "Buttons Smashing - Coin on Button #12" },
            { "16_03_00327", "Buttons Smashing - Coin on Button #13" },
            { "16_01_00008", "Buttons Smashing - Gear - On Button" },
            { "16_01_00009", "Buttons Smashing - Gear - Top Platform" },
        };

        [Description("Buttons Smashing - Hat Platform")]
        public static Dictionary<string, string> ButtonsSmashingHatPlatform = new()
        {
            { "16_07_00050", "Purchase Glitched Taxi Skin" },
        };

        [Description("Pepperoni - Starting Area")]
        public static Dictionary<string, string> PepperoniStartingArea = new()
        {
            { "16_09_00765", "Pepperoni - Checkpoint" },
            { "16_03_00052", "Pepperoni - Coin at Start #1" },
            { "16_03_00054", "Pepperoni - Coin at Start #2" },
            { "16_03_00068", "Pepperoni - Coin at Start #3" },
            { "16_03_00069", "Pepperoni - Coin at Start #4" },
            { "16_03_00084", "Pepperoni - Coin Bag at Start" },
            { "16_01_00006", "Pepperoni - Gear - From Chef Pepe" },
        };

        [Description("Pepperoni - Pizza Ovens")]
        public static Dictionary<string, string> PepperoniPizzaOvens = new()
        {
            { "16_03_00200", "Pepperoni - Coin Bag on Middle Pizza Oven" },
            { "16_03_00297", "Pepperoni - Coin Bag on Top Pizza Oven #1" },
            { "16_03_00296", "Pepperoni - Coin on Top Pizza Oven #1" },
            { "16_03_00295", "Pepperoni - Coin Bag on Top Pizza Oven #2" },
            { "16_03_00299", "Pepperoni - Coin on Top Pizza Oven #2" },
            { "16_03_00298", "Pepperoni - Coin on Top Pizza Oven #3" },
            { "16_03_00301", "Pepperoni - Coin on Top Pizza Oven #4" },
            { "16_03_00300", "Pepperoni - Coin on Top Pizza Oven #5" },
            { "16_03_00303", "Pepperoni - Coin on Top Pizza Oven #6" },
            { "16_03_00302", "Pepperoni - Coin on Top Pizza Oven #7" },
            { "16_03_00306", "Pepperoni - Coin Bag on Top Pizza Oven #3" },
            { "16_03_00305", "Pepperoni - Coin on Top Pizza Oven #8" },
            { "16_03_00304", "Pepperoni - Coin Bag on Top Pizza Oven #4" },
            { "16_07_00045", "Purchase Pizza Man Hat" },
            { "16_01_00007", "Pepperoni - Gear - In the Air" },
        };

        [Description("Stealthy - Starting Area")]
        public static Dictionary<string, string> StealthyStartingArea = new()
        {
            { "16_09_00320", "Stealthy - Starting Checkpoint" },
        };

        [Description("Stealthy - Halfway Up")]
        public static Dictionary<string, string> StealthyHalfwayUp = new()
        {
            { "16_09_00390", "Stealthy - Midway Checkpoint" },
        };

        [Description("Stealthy - Top of the Tower")]
        public static Dictionary<string, string> StealthyTopArea = new()
        {
            { "16_03_00326", "Stealthy - Chest Near Midway Checkpoint" },
            { "16_03_00348", "Stealthy - Safe Near Top" },
            { "16_03_00377", "Stealthy - Coin Bag Surrounding Gear #1" },
            { "16_03_00376", "Stealthy - Coin Surrounding Gear #1" },
            { "16_03_00375", "Stealthy - Chest Surrounding Gear #1" },
            { "16_03_00380", "Stealthy - Coin Surrounding Gear #2" },
            { "16_01_00010", "Stealthy - Gear - Top of Tower" },
            { "16_03_00378", "Stealthy - Coin Surrounding Gear #3" },
            { "16_03_00383", "Stealthy - Chest Surrounding Gear #2" },
            { "16_03_00382", "Stealthy - Coin Surrounding Gear #4" },
            { "16_03_00381", "Stealthy - Coin Bag Surrounding Gear #2" },
            { "16_07_00037", "Purchase Alien Mosk (Good) Hat" },
            { "16_03_00370", "Stealthy - Coin on Ledge on Top of Tower #1" },
            { "16_03_00369", "Stealthy - Coin on Ledge on Top of Tower #2" },
            { "16_03_00368", "Stealthy - Coin on Ledge on Top of Tower #3" },
            { "16_03_00373", "Stealthy - Coin on Ledge on Top of Tower #4" },
            { "16_03_00372", "Stealthy - Coin on Ledge on Top of Tower #5" },
            { "16_03_00371", "Stealthy - Coin on Ledge on Top of Tower #6" },
            { "16_03_00386", "Stealthy - Coin on Ledge on Top of Tower #7" },
            { "16_03_00385", "Stealthy - Coin on Ledge on Top of Tower #8" },
            { "16_03_00384", "Stealthy - Coin on Ledge on Top of Tower #9" },
            { "16_01_00011", "Stealthy - Gear - Shortcut Back Down" },
        };

        [Description("Podium - Starting Area")]
        public static Dictionary<string, string> PodiumStartingArea = new()
        {
            { "16_09_00145", "Podium - Checkpoint" },
        };

        [Description("Podium - First Gear Pillar")]
        public static Dictionary<string, string> PodiumFirstGearPillar = new()
        {
            { "16_03_00276", "Podium - Coin by First Gear #1" },
            { "16_03_00275", "Podium - Coin by First Gear #2" },
            { "16_03_00274", "Podium - Coin by First Gear #3" },
            { "16_03_00273", "Podium - Coin Bag by First Gear" },
            { "16_01_00012", "Podium - Gear - First Gear" },
        };

        [Description("Podium - High Ground")]
        public static Dictionary<string, string> PodiumHighGround = new()
        {
            { "16_03_00331", "Podium - Coin by Hat #1" },
            { "16_03_00330", "Podium - Coin by Hat #2" },
            { "16_03_00329", "Podium - Coin by Hat #3" },
            { "16_03_00328", "Podium - Coin Bag by Hat" },
            { "16_03_00347", "Podium - Coin by Second Gear #1" },
            { "16_03_00346", "Podium - Coin by Second Gear #2" },
            { "16_03_00345", "Podium - Coin by Second Gear #3" },
            { "16_03_00344", "Podium - Coin Bag by Second Gear" },
            { "16_01_00013", "Podium - Gear - Second Gear" },
            { "16_07_00041", "Purchase Gym Bros Hat" },
        };

        [Description("Costipation - Starting Area")]
        public static Dictionary<string, string> CostipationStartingArea = new()
        {
            { "16_09_01910", "Costipation - Checkpoint" },
        };

        [Description("Costipation - Roadway Gear Area")]
        public static Dictionary<string, string> CostipationRoadwayGearArea = new()
        {
            { "16_03_00215", "Costipation - Coin Surrounding Roadway Gear #1" },
            { "16_03_00214", "Costipation - Coin Surrounding Roadway Gear #2" },
            { "16_03_00211", "Costipation - Coin Surrounding Roadway Gear #3" },
            { "16_03_00212", "Costipation - Coin Bag Surrounding Roadway Gear #1" },
            { "16_03_00213", "Costipation - Coin Surrounding Roadway Gear #4" },
            { "16_03_00208", "Costipation - Coin Surrounding Roadway Gear #5" },
            { "16_01_00015", "Costipation - Gear - Roadway" },
            { "16_03_00210", "Costipation - Coin Surrounding Roadway Gear #6" },
            { "16_03_00205", "Costipation - Coin Surrounding Roadway Gear #7" },
            { "16_03_00206", "Costipation - Coin Bag Surrounding Roadway Gear #2" },
            { "16_03_00207", "Costipation - Coin Surrounding Roadway Gear #8" },
            { "16_03_00204", "Costipation - Coin Surrounding Roadway Gear #9" },
            { "16_03_00203", "Costipation - Coin Surrounding Roadway Gear #10" },
        };

        [Description("Costipation - Island Gear Area")]
        public static Dictionary<string, string> CostipationIslandGearArea = new()
        {
            { "16_03_00267", "Costipation - Coin on Gear Island #1" },
            { "16_03_00264", "Costipation - Coin on Gear Island #2" },
            { "16_03_00260", "Costipation - Coin on Gear Island #3" },
            { "16_03_00266", "Costipation - Coin on Gear Island #4" },
            { "16_03_00263", "Costipation - Coin Bag on Gear Island #1" },
            { "16_03_00259", "Costipation - Coin on Gear Island #5" },
            { "16_03_00255", "Costipation - Coin Bag on Gear Island #2" },
            { "16_03_00265", "Costipation - Coin on Gear Island #6" },
            { "16_03_00262", "Costipation - Coin on Gear Island #7" },
            { "16_01_00014", "Costipation - Gear - On Island" },
            { "16_03_00254", "Costipation - Coin on Gear Island #8" },
            { "16_03_00251", "Costipation - Coin on Gear Island #9" },
            { "16_03_00261", "Costipation - Coin Bag on Gear Island #3" },
            { "16_03_00257", "Costipation - Coin on Gear Island #10" },
            { "16_03_00253", "Costipation - Coin Bag on Gear Island #4" },
            { "16_03_00250", "Costipation - Coin on Gear Island #11" },
            { "16_03_00256", "Costipation - Coin on Gear Island #12" },
            { "16_03_00252", "Costipation - Coin on Gear Island #13" },
            { "16_03_00249", "Costipation - Coin on Gear Island #14" },
        };

        [Description("Costipation - Hat Area")]
        public static Dictionary<string, string> CostipationHatArea = new()
        {
            { "16_07_00046", "Purchase Toilet Paper Hat" },
        };

        [Description("Smelly Slimes - Starting Area")]
        public static Dictionary<string, string> SmellySlimesStartingArea = new()
        {
            { "16_09_01448", "Smelly Slimes - Checkpoint by Entrance" },
            { "16_01_00017", "Smelly Slimes - Gear - Pipe Above Entrance" },
        };

        [Description("Smelly Slimes - Sidebars by Entrance")]
        public static Dictionary<string, string> SmellySlimesSidebars = new()
        {
            { "16_03_00093", "Smelly Slimes - Coin Left of Entrance Portal #1" },
            { "16_03_00094", "Smelly Slimes - Coin Left of Entrance Portal #2" },
            { "16_03_00095", "Smelly Slimes - Coin Left of Entrance Portal #3" },
            { "16_03_00096", "Smelly Slimes - Coin Left of Entrance Portal #4" },
            { "16_03_00097", "Smelly Slimes - Coin Left of Entrance Portal #5" },
            { "16_03_00098", "Smelly Slimes - Chest Left of Entrance Portal" },
            { "16_03_00099", "Smelly Slimes - Coin Left of Entrance Portal #6" },
            { "16_03_00100", "Smelly Slimes - Coin Left of Entrance Portal #7" },
            { "16_03_00101", "Smelly Slimes - Coin Left of Entrance Portal #8" },
            { "16_03_00102", "Smelly Slimes - Coin Left of Entrance Portal #9" },
            { "16_03_00103", "Smelly Slimes - Coin Left of Entrance Portal #10" },
            { "16_03_00105", "Smelly Slimes - Coin Right of Entrance Portal #1" },
            { "16_03_00106", "Smelly Slimes - Coin Right of Entrance Portal #2" },
            { "16_03_00107", "Smelly Slimes - Coin Right of Entrance Portal #3" },
            { "16_03_00108", "Smelly Slimes - Coin Right of Entrance Portal #4" },
            { "16_03_00109", "Smelly Slimes - Coin Right of Entrance Portal #5" },
            { "16_03_00110", "Smelly Slimes - Chest Right of Entrance Portal" },
            { "16_03_00111", "Smelly Slimes - Coin Right of Entrance Portal #6" },
            { "16_03_00112", "Smelly Slimes - Coin Right of Entrance Portal #7" },
            { "16_03_00113", "Smelly Slimes - Coin Right of Entrance Portal #8" },
            { "16_03_00114", "Smelly Slimes - Coin Right of Entrance Portal #9" },
            { "16_03_00115", "Smelly Slimes - Coin Right of Entrance Portal #10" },
        };

        [Description("Smelly Slimes - Hat Area")]
        public static Dictionary<string, string> SmellySlimesHatArea = new()
        {
            { "16_07_00048", "Purchase Paper Boat Hat" },
        };

        [Description("Smelly Slimes - Exit Area")]
        public static Dictionary<string, string> SmellySlimesExit = new()
        {
            { "16_01_00016", "Smelly Slimes - Gear - In Slime Near Exit" },
            { "16_03_00070", "Smelly Slimes - Coin on Left of Exit Gear #1" },
            { "16_03_00071", "Smelly Slimes - Coin on Left of Exit Gear #2" },
            { "16_03_00104", "Smelly Slimes - Coin on Left of Exit Gear #3" },
            { "16_03_00152", "Smelly Slimes - Coin on Left of Exit Gear #4" },
            { "16_03_00154", "Smelly Slimes - Coin on Left of Exit Gear #5" },
            { "16_03_00160", "Smelly Slimes - Coin Bag on Left of Exit Gear" },
            { "16_03_00072", "Smelly Slimes - Coin on Right of Exit Gear #1" },
            { "16_03_00073", "Smelly Slimes - Coin on Right of Exit Gear #2" },
            { "16_03_00116", "Smelly Slimes - Coin on Right of Exit Gear #3" },
            { "16_03_00153", "Smelly Slimes - Coin on Right of Exit Gear #4" },
            { "16_03_00155", "Smelly Slimes - Coin on Right of Exit Gear #5" },
            { "16_03_00161", "Smelly Slimes - Coin Bag on Right of Exit Gear" },
            { "16_09_00998", "Smelly Slimes - Checkpoint by Exit" },
        };

        [Description("Heroic Moves - Starting Area")]
        public static Dictionary<string, string> HeroicMovesStartingArea = new()
        {
            { "16_09_01130", "Heroic Moves - Checkpoint" },
            { "16_03_00202", "Heroic Moves - Coin on Beam Ramp #1" },
            { "16_03_00227", "Heroic Moves - Coin on Beam Ramp #2" },
            { "16_03_00245", "Heroic Moves - Coin Bag on Beam Ramp" },
        };

        [Description("Heroic Moves - Building")]
        public static Dictionary<string, string> HeroicMovesEnd = new()
        {
            { "16_03_00357", "Heroic Moves - Coin on Top of Building #1" },
            { "16_03_00359", "Heroic Moves - Coin Bag on Top of Building #1" },
            { "16_03_00362", "Heroic Moves - Coin on Top of Building #2" },
            { "16_03_00354", "Heroic Moves - Coin on Top of Building #3" },
            { "16_03_00364", "Heroic Moves - Coin on Top of Building #4" },
            { "16_03_00355", "Heroic Moves - Coin Bag on Top of Building #2" },
            { "16_01_00019", "Heroic Moves - Gear - On Top of Building" },
            { "16_03_00365", "Heroic Moves - Coin Bag on Top of Building #3" },
            { "16_03_00356", "Heroic Moves - Coin on Top of Building #5" },
            { "16_03_00366", "Heroic Moves - Coin on Top of Building #6" },
            { "16_03_00358", "Heroic Moves - Coin on Top of Building #7" },
            { "16_03_00361", "Heroic Moves - Coin Bag on Top of Building #4" },
            { "16_03_00363", "Heroic Moves - Coin on Top of Building #8" },
            { "16_03_00012", "Heroic Moves - Coin on Bottom of Building #1" },
            { "16_03_00017", "Heroic Moves - Coin on Bottom of Building #2" },
            { "16_03_00022", "Heroic Moves - Coin on Bottom of Building #3" },
            { "16_03_00009", "Heroic Moves - Coin on Bottom of Building #4" },
            { "16_03_00013", "Heroic Moves - Coin Bag on Bottom of Building #1" },
            { "16_03_00018", "Heroic Moves - Coin on Bottom of Building #5" },
            { "16_03_00023", "Heroic Moves - Coin Bag on Bottom of Building #2" },
            { "16_03_00027", "Heroic Moves - Coin on Bottom of Building #6" },
            { "16_03_00010", "Heroic Moves - Coin on Bottom of Building #7" },
            { "16_03_00014", "Heroic Moves - Coin on Bottom of Building #8" },
            { "16_01_00018", "Heroic Moves - Gear - On Bottom of Building" },
            { "16_03_00024", "Heroic Moves - Coin on Bottom of Building #9" },
            { "16_03_00028", "Heroic Moves - Coin on Bottom of Building #10" },
            { "16_03_00011", "Heroic Moves - Coin on Bottom of Building #11" },
            { "16_03_00015", "Heroic Moves - Coin Bag on Bottom of Building #3" },
            { "16_03_00020", "Heroic Moves - Coin on Bottom of Building #12" },
            { "16_03_00025", "Heroic Moves - Coin Bag on Bottom of Building #4" },
            { "16_03_00029", "Heroic Moves - Coin on Bottom of Building #13" },
            { "16_03_00016", "Heroic Moves - Coin on Bottom of Building #14" },
            { "16_03_00021", "Heroic Moves - Coin on Bottom of Building #15" },
            { "16_03_00026", "Heroic Moves - Coin on Bottom of Building #16" },
        };

        [Description("Heroic Moves - Banana Hat Beam")]
        public static Dictionary<string, string> HeroicMovesBananaHatBeam = new()
        {
            { "16_07_00042", "Purchase Banana Hat" },
        };

        [Description("Conveyor Belts - Starting Area")]
        public static Dictionary<string, string> ConveyorBeltsStartingArea = new()
        {
            { "16_09_00794", "Conveyor Belts - Checkpoint" },
        };

        [Description("Conveyor Belts - Platform Above Starting Area")]
        public static Dictionary<string, string> ConveyorBeltsPlatformAboveStartingArea = new()
        {
            { "16_03_00173", "Conveyor Belts - Coin Bag on Platform Above Starting Area #1" },
            { "16_03_00172", "Conveyor Belts - Coin on Platform Above Starting Area #1" },
            { "16_03_00171", "Conveyor Belts - Coin on Platform Above Starting Area #2" },
            { "16_07_00038", "Purchase Crash Test Dummy Hat" },
            { "16_03_00170", "Conveyor Belts - Coin on Platform Above Starting Area #3" },
            { "16_03_00169", "Conveyor Belts - Coin on Platform Above Starting Area #4" },
            { "16_03_00168", "Conveyor Belts - Coin Bag on Platform Above Starting Area #2" },
        };

        [Description("Conveyor Belts - Ducts Above Starting Area")]
        public static Dictionary<string, string> ConveyorBeltsDuctsAboveStartingArea = new()
        {
            { "16_03_00180", "Conveyor Belts - Coin on Ducts Above Starting Area #1" },
            { "16_03_00179", "Conveyor Belts - Coin on Ducts Above Starting Area #2" },
            { "16_03_00183", "Conveyor Belts - Coin on Ducts Above Starting Area #3" },
            { "16_03_00182", "Conveyor Belts - Coin on Ducts Above Starting Area #4" },
            { "16_03_00181", "Conveyor Belts - Coin Bag on Ducts Above Starting Area #1" },
            { "16_03_00178", "Conveyor Belts - Safe on Ducts Above Starting Area" },
            { "16_03_00177", "Conveyor Belts - Coin Bag on Ducts Above Starting Area #2" },
            { "16_03_00176", "Conveyor Belts - Coin on Ducts Above Starting Area #5" },
            { "16_03_00175", "Conveyor Belts - Coin on Ducts Above Starting Area #6" },
        };

        [Description("Conveyor Belts - Lower Path")]
        public static Dictionary<string, string> ConveyorBeltsLowerPath = new()
        {
            { "16_03_00007", "Conveyor Belts - Coin Bag at End of Lower Path #1" },
            { "16_03_00004", "Conveyor Belts - Coin at End of Lower Path #1" },
            { "16_03_00002", "Conveyor Belts - Coin Bag at End of Lower Path #2" },
            { "16_03_00006", "Conveyor Belts - Coin at End of Lower Path #2" },
            { "16_01_00020", "Conveyor Belts - Gear - Lower Path" },
            { "16_03_00001", "Conveyor Belts - Coin at End of Lower Path #3" },
            { "16_03_00005", "Conveyor Belts - Chest at End of Lower Path #1" },
            { "16_03_00000", "Conveyor Belts - Chest at End of Lower Path #2" },
        };

        [Description("Conveyor Belts - Upper Path")]
        public static Dictionary<string, string> ConveyorBeltsUpperPath = new()
        {
            { "16_03_00198", "Conveyor Belts - Coin at End of Upper Path #1" },
            { "16_03_00193", "Conveyor Belts - Coin at End of Upper Path #2" },
            { "16_03_00188", "Conveyor Belts - Coin at End of Upper Path #3" },
            { "16_03_00197", "Conveyor Belts - Coin at End of Upper Path #4" },
            { "16_03_00192", "Conveyor Belts - Coin Bag at End of Upper Path #1" },
            { "16_03_00187", "Conveyor Belts - Coin at End of Upper Path #5" },
            { "16_03_00196", "Conveyor Belts - Coin at End of Upper Path #6" },
            { "16_01_00021", "Conveyor Belts - Gear - Upper Path" },
            { "16_03_00186", "Conveyor Belts - Coin at End of Upper Path #7" },
            { "16_03_00195", "Conveyor Belts - Coin at End of Upper Path #8" },
            { "16_03_00190", "Conveyor Belts - Coin Bag at End of Upper Path #2" },
            { "16_03_00185", "Conveyor Belts - Coin at End of Upper Path #9" },
            { "16_03_00194", "Conveyor Belts - Coin at End of Upper Path #10" },
            { "16_03_00189", "Conveyor Belts - Coin at End of Upper Path #11" },
            { "16_03_00184", "Conveyor Belts - Coin at End of Upper Path #12" },
        };

        [Description("Eye Surgery - Starting Area")]
        public static Dictionary<string, string> EyeSurgeryStartingArea = new()
        {
            { "16_09_00477", "Eye Surgery - Checkpoint" },
            { "16_03_00086", "Eye Surgery - Coin Near Entrance Portal #1" },
            { "16_03_00085", "Eye Surgery - Coin Near Entrance Portal #2" },
            { "16_03_00088", "Eye Surgery - Coin Near Entrance Portal #3" },
            { "16_03_00087", "Eye Surgery - Coin Near Entrance Portal #4" },
            { "16_03_00090", "Eye Surgery - Coin Bag Near Entrance Portal #1" },
            { "16_03_00089", "Eye Surgery - Coin Bag Near Entrance Portal #2" },
            { "16_03_00092", "Eye Surgery - Chest Near Entrance Portal #1" },
            { "16_03_00091", "Eye Surgery - Chest Near Entrance Portal #2" },
        };

        [Description("Eye Surgery - First Gear Area")]
        public static Dictionary<string, string> EyeSurgeryFirstGear = new()
        {
            { "16_03_00075", "Eye Surgery - Coin Bag Surrounding Gear in Back Corner #1" },
            { "16_03_00078", "Eye Surgery - Coin Surrounding Gear in Back Corner #1" },
            { "16_03_00081", "Eye Surgery - Coin Bag Surrounding Gear in Back Corner #2" },
            { "16_03_00076", "Eye Surgery - Coin Surrounding Gear in Back Corner #2" },
            { "16_01_00022", "Eye Surgery - Gear - Back Corner" },
            { "16_03_00082", "Eye Surgery - Coin Surrounding Gear in Back Corner #3" },
            { "16_03_00077", "Eye Surgery - Coin Bag Surrounding Gear in Back Corner #3" },
            { "16_03_00080", "Eye Surgery - Coin Surrounding Gear in Back Corner #4" },
            { "16_03_00083", "Eye Surgery - Coin Bag Surrounding Gear in Back Corner #4" },
        };

        [Description("Eye Surgery - Second Gear Area")]
        public static Dictionary<string, string> EyeSurgerySecondGear = new()
        {
            { "16_07_00044", "Purchase Inception Top Hat" },
            { "16_01_00023", "Eye Surgery - Gear - On Clouds" },
        };

        [Description("Mid Air - Starting Area")]
        public static Dictionary<string, string> MidAirStartingArea = new()
        {
            { "16_09_00030", "Mid Air - Checkpoint" },
        };

        [Description("Mid Air - First Tower")]
        public static Dictionary<string, string> MidAirFirstTower = new()
        {
            { "16_03_00229", "Mid Air - Coin Bag on First Tower #1" },
            { "16_03_00234", "Mid Air - Coin on First Tower #1" },
            { "16_03_00236", "Mid Air - Coin on First Tower #2" },
            { "16_03_00238", "Mid Air - Coin on First Tower #3" },
            { "16_03_00240", "Mid Air - Coin Bag on First Tower #2" },
            { "16_03_00241", "Mid Air - Coin on First Tower #4" },
            { "16_03_00242", "Mid Air - Coin on First Tower #5" },
            { "16_03_00243", "Mid Air - Coin on First Tower #6" },
            { "16_03_00244", "Mid Air - Coin Bag on First Tower #3" },
            { "16_03_00239", "Mid Air - Coin on First Tower #7" },
            { "16_03_00237", "Mid Air - Coin on First Tower #8" },
            { "16_03_00235", "Mid Air - Coin on First Tower #9" },
            { "16_03_00233", "Mid Air - Coin Bag on First Tower #4" },
            { "16_03_00232", "Mid Air - Coin on First Tower #10" },
            { "16_03_00231", "Mid Air - Coin on First Tower #11" },
            { "16_03_00230", "Mid Air - Coin on First Tower #12" },
            { "16_01_00024", "Mid Air - Gear - On Tallest Tower" },
        };

        [Description("Mid Air - Upper Area")]
        public static Dictionary<string, string> MidAirUpperArea = new()
        {
            { "16_01_00025", "Mid Air - Gear - On Falling Platforms" },
            { "16_07_00036", "Purchase Satellite Dish Hat" },
        };

        [Description("Infiltration - Starting Area")]
        public static Dictionary<string, string> InfiltrationStartingArea = new()
        {
            { "16_09_00300", "Infiltration - Checkpoint" },
        };

        [Description("Infiltration - Middle Layer")]
        public static Dictionary<string, string> InfiltrationMiddleLayer = new()
        {
            { "16_03_00389", "Infiltration - Coin in Middle Section #1" },
            { "16_03_00392", "Infiltration - Coin in Middle Section #2" },
            { "16_03_00395", "Infiltration - Coin in Middle Section #3" },
            { "16_03_00387", "Infiltration - Coin Bag in Middle Section #1" },
            { "16_03_00390", "Infiltration - Coin in Middle Section #4" },
            { "16_03_00393", "Infiltration - Coin in Middle Section #5" },
            { "16_03_00396", "Infiltration - Coin in Middle Section #6" },
            { "16_03_00398", "Infiltration - Coin Bag in Middle Section #2" },
            { "16_03_00388", "Infiltration - Coin in Middle Section #7" },
            { "16_03_00391", "Infiltration - Coin in Middle Section #8" },
            { "16_03_00394", "Infiltration - Coin Bag in Middle Section #3" },
            { "16_03_00397", "Infiltration - Coin in Middle Section #9" },
            { "16_03_00399", "Infiltration - Coin in Middle Section #10" },
        };

        [Description("Infiltration - Upper Layer")]
        public static Dictionary<string, string> InfiltrationUpperLayer = new()
        {
            { "16_03_00424", "Infiltration - Coin Surrounding Upper Gear #1" },
            { "16_03_00425", "Infiltration - Coin Surrounding Upper Gear #2" },
            { "16_03_00420", "Infiltration - Coin Surrounding Upper Gear #3" },
            { "16_03_00421", "Infiltration - Coin Surrounding Upper Gear #4" },
            { "16_03_00422", "Infiltration - Coin Bag Surrounding Upper Gear #1" },
            { "16_03_00423", "Infiltration - Coin Surrounding Upper Gear #5" },
            { "16_03_00417", "Infiltration - Coin Bag Surrounding Upper Gear #2" },
            { "16_01_00026", "Infiltration - Gear - Upper Section" },
            { "16_03_00419", "Infiltration - Coin Bag Surrounding Upper Gear #3" },
            { "16_03_00413", "Infiltration - Coin Surrounding Upper Gear #6" },
            { "16_03_00414", "Infiltration - Coin Bag Surrounding Upper Gear #4" },
            { "16_03_00415", "Infiltration - Coin Surrounding Upper Gear #7" },
            { "16_03_00416", "Infiltration - Coin Surrounding Upper Gear #8" },
            { "16_03_00411", "Infiltration - Coin Surrounding Upper Gear #9" },
            { "16_03_00412", "Infiltration - Coin Surrounding Upper Gear #10" },
        };

        [Description("Infiltration - Lower Layer")]
        public static Dictionary<string, string> InfiltrationLowerLayer = new()
        {
            { "16_07_00047", "Purchase Pod Hat" },
            { "16_01_00027", "Infiltration - Gear - Lower Section" }
        };

        [Description("Far Far Away - Starting Area")]
        public static Dictionary<string, string> FarFarAwayStartingArea = new()
        {
            { "16_09_00775", "Far Far Away - Checkpoint" },
        };

        [Description("Far Far Away - Gear Areas")]
        public static Dictionary<string, string> FarFarAwayGearAreas = new()
        {
            { "16_03_00134", "Far Far Away - Coin Surrounding First Gear #1" },
            { "16_03_00139", "Far Far Away - Chest Surrounding First Gear #1" },
            { "16_03_00144", "Far Far Away - Coin Surrounding First Gear #2" },
            { "16_03_00131", "Far Far Away - Coin Surrounding First Gear #3" },
            { "16_03_00135", "Far Far Away - Coin Bag Surrounding First Gear #1" },
            { "16_03_00140", "Far Far Away - Coin Surrounding First Gear #4" },
            { "16_03_00145", "Far Far Away - Coin Bag Surrounding First Gear #2" },
            { "16_03_00149", "Far Far Away - Coin Surrounding First Gear #5" },
            { "16_03_00132", "Far Far Away - Chest Surrounding First Gear #2" },
            { "16_03_00136", "Far Far Away - Coin Surrounding First Gear #6" },
            { "16_01_00029", "Far Far Away - Gear - First Gear" },
            { "16_03_00146", "Far Far Away - Coin Surrounding First Gear #7" },
            { "16_03_00150", "Far Far Away - Chest Surrounding First Gear #3" },
            { "16_03_00133", "Far Far Away - Coin Surrounding First Gear #8" },
            { "16_03_00137", "Far Far Away - Coin Bag Surrounding First Gear #3" },
            { "16_03_00142", "Far Far Away - Coin Surrounding First Gear #9" },
            { "16_03_00147", "Far Far Away - Coin Bag Surrounding First Gear #4" },
            { "16_03_00151", "Far Far Away - Coin Surrounding First Gear #10" },
            { "16_03_00138", "Far Far Away - Coin Surrounding First Gear #11" },
            { "16_03_00143", "Far Far Away - Chest Surrounding First Gear #4" },
            { "16_03_00148", "Far Far Away - Coin Surrounding First Gear #12" },
            { "16_03_00034", "Far Far Away - Coin Surrounding Second Gear #1" },
            { "16_03_00039", "Far Far Away - Coin Surrounding Second Gear #2" },
            { "16_03_00044", "Far Far Away - Coin Surrounding Second Gear #3" },
            { "16_03_00031", "Far Far Away - Coin Surrounding Second Gear #4" },
            { "16_03_00035", "Far Far Away - Coin Surrounding Second Gear #5" },
            { "16_03_00040", "Far Far Away - Coin Bag Surrounding Second Gear #1" },
            { "16_03_00045", "Far Far Away - Coin Surrounding Second Gear #6" },
            { "16_03_00049", "Far Far Away - Coin Surrounding Second Gear #7" },
            { "16_03_00032", "Far Far Away - Coin Surrounding Second Gear #8" },
            { "16_03_00036", "Far Far Away - Coin Bag Surrounding Second Gear #2" },
            { "16_01_00028", "Far Far Away - Gear - Second Gear" },
            { "16_03_00046", "Far Far Away - Coin Bag Surrounding Second Gear #3" },
            { "16_03_00050", "Far Far Away - Coin Surrounding Second Gear #9" },
            { "16_03_00033", "Far Far Away - Coin Surrounding Second Gear #10" },
            { "16_03_00037", "Far Far Away - Coin Surrounding Second Gear #11" },
            { "16_03_00042", "Far Far Away - Coin Bag Surrounding Second Gear #4" },
            { "16_03_00047", "Far Far Away - Coin Surrounding Second Gear #12" },
            { "16_03_00051", "Far Far Away - Coin Surrounding Second Gear #13" },
            { "16_03_00038", "Far Far Away - Coin Surrounding Second Gear #14" },
            { "16_03_00043", "Far Far Away - Coin Surrounding Second Gear #15" },
            { "16_03_00048", "Far Far Away - Coin Surrounding Second Gear #16" },
        };

        [Description("Far Far Away - Hat Pillar")]
        public static Dictionary<string, string> FarFarAwayHatPillar = new()
        {
            { "16_07_00043", "Purchase Bunny Hat" },
        };

        [Description("Mosk's Rocket - Special Rules")]
        public static Dictionary<string, string> RocketSpecialRules = new()
        {
            { "Mosk's Rocket - Coin Bag on Steps to Final Floor", "J1/GP" },
            { "Bomb-it - Gear - Bomb Car Ramps", "X1/J1" },
            { "Buttons Smashing - Gear - Top Platform", "X1/J1" },
            { "Pepperoni - Gear - From Chef Pepe", "X3/J1 & B1" },
            { "Stealthy - Gear - Shortcut Back Down", "NGS/X1/GS" },
            { "Smelly Slimes - Gear - Pipe Above Entrance", $"B2 & X2/J1 | X2+B1 & {{{GetDescription(nameof(SmellySlimesExit))}}} | X3+J1" },
            { "Mid Air - Gear - On Tallest Tower", "B1 & X1/J1" }
        };

        #endregion

        #region Time Trial: Baby Steps!

        [Description("Baby Steps! - Starting Area")]
        public static Dictionary<string, string> BabyStepsStartingArea = new()
        {
            { string.Empty, nameof(BabyStepsStartingArea) + " - !PLACEHOLDER!" },
        };

        [Description("Baby Steps! - Main Area")]
        public static Dictionary<string, string> BabyStepsMainArea = new()
        {
            { "17_01_00000", "Baby Steps! - Gear - Center" },
            { "17_01_00003", "Baby Steps! - Gear - Above Boost Ramp" },
            { "17_01_00004", "Baby Steps! - Gear - Lower Corner" },
            { "17_01_00002", "Baby Steps! - Gear - Upper Corner" },
        };

        [Description("Baby Steps! - Pillar")]
        public static Dictionary<string, string> BabyStepsPillar = new()
        {
            { "17_01_00001", "Baby Steps! - Gear - Pillar" },
        };

        #endregion

        #region Time Trial: Getting Gud!

        [Description("Getting Gud! - Starting Area")]
        public static Dictionary<string, string> GettingGudStartingArea = new()
        {
            { string.Empty, nameof(GettingGudStartingArea) + " - !PLACEHOLDER!" },
        };

        [Description("Getting Gud! - Lower Spikes")]
        public static Dictionary<string, string> GettingGudLowerSpikes = new()
        {
            { "18_01_00004", "Getting Gud! - Gear - In Spikes Left of Start" },
            { "18_01_00005", "Getting Gud! - Gear - In Spikes Right of Start" },
        };

        [Description("Getting Gud! - Middle Floor")]
        public static Dictionary<string, string> GettingGudMiddleFloor = new()
        {
            { "18_01_00002", "Getting Gud! - Gear - In Front of Start" },
            { "18_01_00003", "Getting Gud! - Gear - Behind Start" },
        };

        [Description("Getting Gud! - High Ground")]
        public static Dictionary<string, string> GettingGudHighGround = new()
        {
            { "18_01_00000", "Getting Gud! - Gear - High Platform" },
        };

        [Description("Getting Gud! - In the Air")]
        public static Dictionary<string, string> GettingGudInTheAir = new()
        {
            { "18_01_00001", "Getting Gud! - Gear - In the Air" },
            { "<SPECIAL>", "Getting Gud! - Complete Time Attack" }
        };

        public static Dictionary<string, string> GettingGudSpecialRules = new()
        {
            { "Getting Gud! - Complete Time Attack", "J1/Spike" }
        };

        #endregion

        #region Time Trial: Pro Tricks!

        [Description("Pro Tricks! - Starting Area")]
        public static Dictionary<string, string> ProTricksStartingArea = new()
        {
            { "19_01_00007", "Pro Tricks! - Gear - #1 Near Spikes at Start" },
            { "19_01_00008", "Pro Tricks! - Gear - #2 Above Ramps" }
        };

        [Description("Pro Tricks! - First Gap Ramp")]
        public static Dictionary<string, string> ProTricksFirstGapRamp = new()
        {
            { "19_01_00002", "Pro Tricks! - Gear - #3 Above Gap" },
            { "19_01_00001", "Pro Tricks! - Gear - #4 On Ramp Island" },
        };

        [Description("Pro Tricks! - Middle Section")]
        public static Dictionary<string, string> ProTricksMiddleSection = new()
        {
            { "19_01_00003", "Pro Tricks! - Gear - #5 After Gap" },
            { "19_01_00000", "Pro Tricks! - Gear - #6 Sharp Turn Through Spikes" },
            { "19_01_00005", "Pro Tricks! - Gear - #7 On Flat Island" },
        };

        [Description("Pro Tricks! - Final Section")]
        public static Dictionary<string, string> ProTricksFinalSection = new()
        {
            { "19_01_00006", "Pro Tricks! - Gear - #8 On Ramp Pillar" },
            { "19_01_00004", "Pro Tricks! - Gear - #9 Cliff Above Start" },
            { "<SPECIAL>", "Pro Tricks! - Complete Time Attack" }
        };

        public static Dictionary<string, string> ProTricksSpecialRules = new()
        {
            { "Pro Tricks! - Gear - #2 Above Ramps", "B1/J2 | X2+J1" },
            { "Pro Tricks! - Complete Time Attack", $"B1 | X3+J1" },
        };

        #endregion

        #region Special Regions

        // Regions that don't correspond to any level but need to exist for one reason or another
        // Not handling these here, manually making the json in the APWorld. But need to make them for connection purposes

        [Description("Any Hat World")]
        public static Dictionary<string, string> AnyHatWorld = new()
        {
            { string.Empty, nameof(AnyHatWorld) + " - !PLACEHOLDER!" },
        };

        [Description("Propeller Cap Access")]
        public static Dictionary<string, string> PropellerHatPurchasable = new()
        {
            { string.Empty, nameof(PropellerHatPurchasable) + " - !PLACEHOLDER!" },
        };
        
        #endregion

        public static List<Tuple<string, Dictionary<string, string>>> KnownIDs =
        [
            // Hub IDs
            new(GetDescription(nameof(GrannysIslandStart)), GrannysIslandStart),
            new(GetDescription(nameof(GrannysIslandMoat)), GrannysIslandMoat),
            new(GetDescription(nameof(GrannysIslandMain)), GrannysIslandMain),
            new(GetDescription(nameof(GrannysIslandPipeArea)), GrannysIslandPipeArea),
            new(GetDescription(nameof(GrannysIslandBrokenPierShallow)), GrannysIslandBrokenPierShallow),
            new(GetDescription(nameof(GrannysIslandBrokenPierDeep)), GrannysIslandBrokenPierDeep),
            new(GetDescription(nameof(GrannysIslandLabHillHighGround)), GrannysIslandLabHillHighGround),
            new(GetDescription(nameof(GrannysIslandExpert1HighGround)), GrannysIslandExpert1HighGround),
            new(GetDescription(nameof(GrannysIslandExpert2HighGround)), GrannysIslandExpert2HighGround),
            new(GetDescription(nameof(GrannysIslandHighGround)), GrannysIslandHighGround),
            new(GetDescription(nameof(GrannysIslandInTheSky)), GrannysIslandInTheSky),
            new(GetDescription(nameof(GrannysIslandRocketTopCoins)), GrannysIslandRocketTopCoins),
            new(GetDescription(nameof(GrannysIslandRocketTopGear)), GrannysIslandRocketTopGear),
            new(GetDescription(nameof(GrannysIslandConstructionArch)), GrannysIslandConstructionArch),
            new(GetDescription(nameof(GrannysIslandOceanPillar)), GrannysIslandOceanPillar),
            new(GetDescription(nameof(GrannysIslandTowardsSewerIsland1)), GrannysIslandTowardsSewerIsland1),
            new(GetDescription(nameof(GrannysIslandTowardsSewerIsland2)), GrannysIslandTowardsSewerIsland2),
            new(GetDescription(nameof(GrannysIslandTowardsSewerIsland2Tree)), GrannysIslandTowardsSewerIsland2Tree),
            new(GetDescription(nameof(GrannysIslandSewerIsland)), GrannysIslandSewerIsland),
            new(GetDescription(nameof(GrannysIslandSewerIslandUpper)), GrannysIslandSewerIslandUpper),
            new(GetDescription(nameof(GrannysIslandCloroPhilIsland)), GrannysIslandCloroPhilIsland),
            new(GetDescription(nameof(GrannysIslandHighPillarByLab)), GrannysIslandHighPillarByLab),
            new(GetDescription(nameof(GrannysIslandCrashAgainIsland)), GrannysIslandCrashAgainIsland),
            new(GetDescription(nameof(GrannysIslandCrashAgainRoof)), GrannysIslandCrashAgainRoof),

            new(GetDescription(nameof(HubHatWorld)), HubHatWorld),
            new(GetDescription(nameof(HubLawFirm)), HubLawFirm),
            new(GetDescription(nameof(HubLawFirmJump)), HubLawFirmJump),
            new(GetDescription(nameof(HubCrashAgainStartingArea)), HubCrashAgainStartingArea),
            new(GetDescription(nameof(HubCrashAgainEnd)), HubCrashAgainEnd),
            new(GetDescription(nameof(HubIceCreamTruckBase)), HubIceCreamTruckBase),
            new(GetDescription(nameof(HubIceCreamTruckHighGround)), HubIceCreamTruckHighGround),
            new(GetDescription(nameof(HubPizzaOven)), HubPizzaOven),
            new(GetDescription(nameof(HubPizzaOvenPillar)), HubPizzaOvenPillar),

            new(GetDescription(nameof(MoriosLabGroundFloor)), MoriosLabGroundFloor),
            new(GetDescription(nameof(MoriosWardrobe)), MoriosWardrobe),
            new(GetDescription(nameof(MoriosLabGroundFloorFirstWrench)), MoriosLabGroundFloorFirstWrench),
            new(GetDescription(nameof(MoriosLabGroundFloorSecondWrench)), MoriosLabGroundFloorSecondWrench),
            new(GetDescription(nameof(MoriosLabGroundFloorLowestBolt)), MoriosLabGroundFloorLowestBolt),
            new(GetDescription(nameof(MoriosLabGroundFloorBolts)), MoriosLabGroundFloorBolts),
            new(GetDescription(nameof(MoriosLabGroundFloorArcadeGearAlcove)), MoriosLabGroundFloorArcadeGearAlcove),
            new(GetDescription(nameof(MoriosLabGroundFloorOrangeBlocks)), MoriosLabGroundFloorOrangeBlocks),
            new(GetDescription(nameof(MoriosLabBunnyLedge)), MoriosLabBunnyLedge),
            new(GetDescription(nameof(MoriosLabSecondFloor)), MoriosLabSecondFloor),
            new(GetDescription(nameof(MoriosLabPsychoTaxi)), MoriosLabPsychoTaxi),
            new(GetDescription(nameof(MoriosLabSecondFloorAboveDemoWall)), MoriosLabSecondFloorAboveDemoWall),
            new(GetDescription(nameof(MoriosLabSecondFloorAfterDemoWall)), MoriosLabSecondFloorAfterDemoWall),
            new(GetDescription(nameof(MoriosLabSecondFloorTrueDemoWall)), MoriosLabSecondFloorTrueDemoWall),
            new(GetDescription(nameof(MoriosLabSecondFloorInTrueDemoWall)), MoriosLabSecondFloorInTrueDemoWall),
            new(GetDescription(nameof(MoriosLabSecondFloorAfterTrueDemoWall)), MoriosLabSecondFloorAfterTrueDemoWall),
            new(GetDescription(nameof(MoriosLabSecondFloorShortcutPipe)), MoriosLabSecondFloorShortcutPipe),
            new(GetDescription(nameof(MoriosLabSecondFloorShortcutPipeFalling)), MoriosLabSecondFloorShortcutPipeFalling),
            new(GetDescription(nameof(MoriosLabPathToMoriosRoom)), MoriosLabPathToMoriosRoom),
            new(GetDescription(nameof(MoriosLabMoriosRoomOutside)), MoriosLabMoriosRoomOutside),
            new(GetDescription(nameof(MoriosLabMoriosRoomInside)), MoriosLabMoriosRoomInside),
            new(GetDescription(nameof(MoriosLabMoriosRoomInsideJump)), MoriosLabMoriosRoomInsideJump),
            new(GetDescription(nameof(MoriosLabThirdFloor)), MoriosLabThirdFloor),
            new(GetDescription(nameof(MoriosLabThirdFloorWrenchesLower)), MoriosLabThirdFloorWrenchesLower),
            new(GetDescription(nameof(MoriosLabThirdFloorWrenchesMiddle)), MoriosLabThirdFloorWrenchesMiddle),
            new(GetDescription(nameof(MoriosLabThirdFloorWrenchesUpperInTrueDemoWall)), MoriosLabThirdFloorWrenchesUpperInTrueDemoWall),
            new(GetDescription(nameof(MoriosLabThirdFloorWrenchesUpper)), MoriosLabThirdFloorWrenchesUpper),
            new(GetDescription(nameof(MoriosLabThirdFloorGearWrench)), MoriosLabThirdFloorGearWrench),
            new(GetDescription(nameof(MoriosLabFourthFloor)), MoriosLabFourthFloor),
            new(GetDescription(nameof(MoriosLabFourthFloorSpikyCliffs)), MoriosLabFourthFloorSpikyCliffs),
            new(GetDescription(nameof(MoriosLabFourthFloorSpikyBunnyAlcove)), MoriosLabFourthFloorSpikyBunnyAlcove),
            new(GetDescription(nameof(MoriosLabLedgeAboveMauriziosCity)), MoriosLabLedgeAboveMauriziosCity),
            new(GetDescription(nameof(MoriosLabFifthFloorCrashTestArea)), MoriosLabFifthFloorCrashTestArea),
            new(GetDescription(nameof(MoriosLabFifthFloorMoriosMindArea)), MoriosLabFifthFloorMoriosMindArea),
            new(GetDescription(nameof(MoriosLabFifthFloorDreamMachine)), MoriosLabFifthFloorDreamMachine),
            new(GetDescription(nameof(MoriosLabFifthFloorRuinedObservatoryArea)), MoriosLabFifthFloorRuinedObservatoryArea),
            new(GetDescription(nameof(MoriosLabFifthFloorGoldenPropeller)), MoriosLabFifthFloorGoldenPropeller),
            new(GetDescription(nameof(MoriosLabMiddleFloorsGoldenPropeller)), MoriosLabMiddleFloorsGoldenPropeller),
            new(GetDescription(nameof(MoriosLabMiddleFloorsGoldenPropellerTwo)), MoriosLabMiddleFloorsGoldenPropellerTwo),
            new(GetDescription(nameof(MoriosLabFifthFloorShortcutPipe)), MoriosLabFifthFloorShortcutPipe),
            new(GetDescription(nameof(MoriosLabFifthFloorLowerLedge)), MoriosLabFifthFloorLowerLedge),
            new(GetDescription(nameof(MoriosLabFifthToSixthFloorStair)), MoriosLabFifthToSixthFloorStair),
            new(GetDescription(nameof(MoriosLabFifthFloorLowPillars)), MoriosLabFifthFloorLowPillars),
            new(GetDescription(nameof(MoriosLabFifthFloorHighPillars)), MoriosLabFifthFloorHighPillars),
            new(GetDescription(nameof(MoriosLabFinalFloor)), MoriosLabFinalFloor),
            new(GetDescription(nameof(MoriosLabFinalFloorPipes)), MoriosLabFinalFloorPipes),
            new(GetDescription(nameof(MoriosLabFinalFloorBunnyShortcutUpper)), MoriosLabFinalFloorBunnyShortcutUpper),
            new(GetDescription(nameof(MoriosLabFinalFloorBunnyShortcutLower)), MoriosLabFinalFloorBunnyShortcutLower),
            new(GetDescription(nameof(MoriosLabFinalFloorCatwalk)), MoriosLabFinalFloorCatwalk),
            new(GetDescription(nameof(MoriosLabOutOfBounds)), MoriosLabOutOfBounds),

            new(GetDescription(nameof(MoriosLabGroundFloorGoldenPropeller)), MoriosLabGroundFloorGoldenPropeller),

            // Morio's Island Areas
            new(GetDescription(nameof(MoriosIslandStartingArea)), MoriosIslandStartingArea),
            new(GetDescription(nameof(MoriosIslandFirstHurdle)), MoriosIslandFirstHurdle),
            new(GetDescription(nameof(MoriosIslandLedgesAboveStart)), MoriosIslandLedgesAboveStart),
            new(GetDescription(nameof(MoriosIslandHighGround)), MoriosIslandHighGround),
            new(GetDescription(nameof(MoriosIslandIslandNearMoriOTron)), MoriosIslandIslandNearMoriOTron),
            new(GetDescription(nameof(MoriosIslandHomeIsland)), MoriosIslandHomeIsland),
            new(GetDescription(nameof(MoriosIslandLowStoneArch)), MoriosIslandLowStoneArch),
            new(GetDescription(nameof(MoriosIslandFirstBunnyArch)), MoriosIslandFirstBunnyArch),
            new(GetDescription(nameof(MoriosIslandSecondBunnyArch)), MoriosIslandSecondBunnyArch),
            new(GetDescription(nameof(MoriosIslandCenterIsland)), MoriosIslandCenterIsland),
            new(GetDescription(nameof(MoriosIslandHighestGround)), MoriosIslandHighestGround),

            new(GetDescription(nameof(MoriosHomeStartingArea)), MoriosHomeStartingArea),
            new(GetDescription(nameof(MoriosHomeExpert2)), MoriosHomeExpert2),
            new(GetDescription(nameof(MoriosHomeHighGround)), MoriosHomeHighGround),
            new(GetDescription(nameof(MoriosHomeBeforeBedPillars)), MoriosHomeBeforeBedPillars),
            new(GetDescription(nameof(MoriosHomeBedPillars)), MoriosHomeBedPillars),
            new(GetDescription(nameof(MoriosHomeLoft)), MoriosHomeLoft),
            new(GetDescription(nameof(MoriosHomeKitchen)), MoriosHomeKitchen),
            new(GetDescription(nameof(MoriosHomeKitchenExpert2)), MoriosHomeKitchenExpert2),
            new(GetDescription(nameof(MoriosHomeKitchenHighGround)), MoriosHomeKitchenHighGround),

            new(GetDescription(nameof(WeirdTunnelsEntrance)), WeirdTunnelsEntrance),
            new(GetDescription(nameof(WeirdTunnelsExpert2)), WeirdTunnelsExpert2),
            new(GetDescription(nameof(WeirdTunnelsExpert3)), WeirdTunnelsExpert3),
            new(GetDescription(nameof(WeirdTunnelsHighGround)), WeirdTunnelsHighGround),

            // Bombeach Areas
            new (GetDescription(nameof(BombeachStartingArea)), BombeachStartingArea),
            new (GetDescription(nameof(BombeachEasyBombJumps)), BombeachEasyBombJumps),
            new (GetDescription(nameof(BombeachExpert1BombJumps)), BombeachExpert1BombJumps),
            new (GetDescription(nameof(BombeachExpert2BombJumps)), BombeachExpert2BombJumps),
            new (GetDescription(nameof(BombeachJumpOrBoost)), BombeachJumpOrBoost),
            new (GetDescription(nameof(BombeachDistantHighIslands)), BombeachDistantHighIslands),
            new (GetDescription(nameof(BombeachOrangeBlockIsland)), BombeachOrangeBlockIsland),
            new (GetDescription(nameof(BombeachBunnyPillar)), BombeachBunnyPillar),
            new (GetDescription(nameof(BombeachOrangeBlockBridge)), BombeachOrangeBlockBridge),
            new (GetDescription(nameof(Cave)), Cave),
            new (GetDescription(nameof(BombeachHatWorld)), BombeachHatWorld),

            // Arcade Panik Areas
            new(GetDescription(nameof(ArcadePlazaStartingArea)), ArcadePlazaStartingArea),
            new(GetDescription(nameof(ArcadePlazaOutskirts)), ArcadePlazaOutskirts),
            new(GetDescription(nameof(ArcadePanikHatWorld)), ArcadePanikHatWorld),
            new(GetDescription(nameof(ArcadePanikStartingArea)), ArcadePanikStartingArea),
            new(GetDescription(nameof(ArcadePanikBowlingAlleyLedge)), ArcadePanikBowlingAlleyLedge),
            new(GetDescription(nameof(ArcadePanikExpert1Jump)), ArcadePanikExpert1Jump),
            new(GetDescription(nameof(ArcadePanikPinballArea)), ArcadePanikPinballArea),
            new(GetDescription(nameof(ArcadePanikRaceTrackArea)), ArcadePanikRaceTrackArea),
            new(GetDescription(nameof(ArcadePanikTirePillars)), ArcadePanikTirePillars),
            new(GetDescription(nameof(ArcadePanikCliffAboveCrazyBallz)), ArcadePanikCliffAboveCrazyBallz),
            new(GetDescription(nameof(FlipperStartingArea)), FlipperStartingArea),
            new(GetDescription(nameof(FlipperLaterArea)), FlipperLaterArea),
            new(GetDescription(nameof(FlipperUpperArea)), FlipperUpperArea),

            // Pizza Time Areas
            new(GetDescription(nameof(PizzaTimeStartingArea)), PizzaTimeStartingArea),
            new(GetDescription(nameof(PizzaTimeOilPumps)), PizzaTimeOilPumps),
            new(GetDescription(nameof(PizzaTimeHouseOnFirstIsland)), PizzaTimeHouseOnFirstIsland),
            new(GetDescription(nameof(PizzaTimeAccessibleLedges)), PizzaTimeAccessibleLedges),
            new(GetDescription(nameof(PizzaTimeLessAccessibleLedges)), PizzaTimeLessAccessibleLedges),
            new(GetDescription(nameof(PizzaTimeLedgeLeftOfFinalRoundabout)), PizzaTimeLedgeLeftOfFinalRoundabout),
            new(GetDescription(nameof(PizzaTimeHighGround)), PizzaTimeHighGround),
            new(GetDescription(nameof(PizzaTimeSecondMainIslandMountainLow)), PizzaTimeSecondMainIslandMountainLow),
            new(GetDescription(nameof(PizzaTimeSecondMainIslandMountain)), PizzaTimeSecondMainIslandMountain),
            new(GetDescription(nameof(PizzaTimeBunnyIslandUpper)), PizzaTimeBunnyIslandUpper),
            new(GetDescription(nameof(PizzaTimeBunnyIslandLower)), PizzaTimeBunnyIslandLower),
            new(GetDescription(nameof(PizzaTimeFloatingOrangeIsland)), PizzaTimeFloatingOrangeIsland),
            new(GetDescription(nameof(PizzaTimeSpiresNearStart)), PizzaTimeSpiresNearStart),
            new(GetDescription(nameof(PizzaTimeUpperPizzaPath)), PizzaTimeUpperPizzaPath),
            new(GetDescription(nameof(PizzaTimePizzaKing)), PizzaTimePizzaKing),
            new(GetDescription(nameof(PizzaTimeOrangeBlockBridge)), PizzaTimeOrangeBlockBridge),
            new(GetDescription(nameof(PizzaTimeIslandAfterOrangeBlockBridge)), PizzaTimeIslandAfterOrangeBlockBridge),

            new(GetDescription(nameof(PizzaTimeHatWorld)), PizzaTimeHatWorld),

            new(GetDescription(nameof(FourHundredDegrees)), FourHundredDegrees),
            new(GetDescription(nameof(SixHundredDegrees)), SixHundredDegrees),
            new(GetDescription(nameof(NineHundredDegrees)), NineHundredDegrees),

            new(GetDescription(nameof(PizzaTimeSewer)), PizzaTimeSewer),

            // Tosla's Offices Areas
            new(GetDescription(nameof(ToslaSquareStartingArea)), ToslaSquareStartingArea),
            new(GetDescription(nameof(ToslaSquareToslaSign)), ToslaSquareToslaSign),
            new(GetDescription(nameof(ToslaSquareLowerBuildings)), ToslaSquareLowerBuildings),
            new(GetDescription(nameof(ToslaSquareMediumHighBuildings)), ToslaSquareMediumHighBuildings),
            new(GetDescription(nameof(ToslaSquareHighGround)), ToslaSquareHighGround),
            new(GetDescription(nameof(ToslaSquareHighestGround)), ToslaSquareHighestGround),
            new(GetDescription(nameof(ToslaOfficesGroundFloor)), ToslaOfficesGroundFloor),
            new(GetDescription(nameof(ToslaOfficesSecondFloor)), ToslaOfficesSecondFloor),
            new(GetDescription(nameof(ToslaOfficesThirdFloorStartingArea)), ToslaOfficesThirdFloorStartingArea),
            new(GetDescription(nameof(ToslaOfficesThirdFloorPostSpring)), ToslaOfficesThirdFloorPostSpring),
            new(GetDescription(nameof(ToslaOfficesFourthFloorStartingArea)), ToslaOfficesFourthFloorStartingArea),
            new(GetDescription(nameof(ToslaOfficesFourthFloorLedgeNearStart)), ToslaOfficesFourthFloorLedgeNearStart),
            new(GetDescription(nameof(ToslaOfficesFourthFloorAfterLedge)), ToslaOfficesFourthFloorAfterLedge),
            new(GetDescription(nameof(ToslaOfficesFourthFloorAfterGoldenSpring)), ToslaOfficesFourthFloorAfterGoldenSpring),
            new(GetDescription(nameof(ToslaOfficesFourthFloorHighGround)), ToslaOfficesFourthFloorHighGround),
            new(GetDescription(nameof(ToslaOfficesFifthFloorStartingArea)), ToslaOfficesFifthFloorStartingArea),
            new(GetDescription(nameof(ToslaOfficesFifthFloorGoldenSpringArea)), ToslaOfficesFifthFloorGoldenSpringArea),
            new(GetDescription(nameof(ToslaOfficesFifthFloorExitArea)), ToslaOfficesFifthFloorExitArea),
            new(GetDescription(nameof(ToslaOfficesFinalFloorStartingArea)), ToslaOfficesFinalFloorStartingArea),
            new(GetDescription(nameof(ToslaOfficesFinalFloorBossFight)), ToslaOfficesFinalFloorBossFight),
            new(GetDescription(nameof(ToslaOfficesEmployeesOnlyStartingArea)), ToslaOfficesEmployeesOnlyStartingArea),
            new(GetDescription(nameof(ToslaOfficesEmployeesOnlyHigherGround)), ToslaOfficesEmployeesOnlyHigherGround),

            // Gym Gears Areas
            new(GetDescription(nameof(GymGearsStartingArea)), GymGearsStartingArea),
            new(GetDescription(nameof(GymGearsExpert1)), GymGearsExpert1),
            new(GetDescription(nameof(GymGearsExpert2)), GymGearsExpert2),
            new(GetDescription(nameof(GymGearsExpert2Boost)), GymGearsExpert2Boost),
            new(GetDescription(nameof(GymGearsExpert3Boost)), GymGearsExpert3Boost),
            new(GetDescription(nameof(GymGearsHiddenCoins)), GymGearsHiddenCoins),

            // Fecal Matters Areas
            new(GetDescription(nameof(FecalMattersStartingArea)), FecalMattersStartingArea),
            new(GetDescription(nameof(FecalMattersRoundaboutHillTier1)), FecalMattersRoundaboutHillTier1),
            new(GetDescription(nameof(FecalMattersRoundaboutHillTier3)), FecalMattersRoundaboutHillTier3),
            new(GetDescription(nameof(FecalMattersBoostOrJump)), FecalMattersBoostOrJump),
            new(GetDescription(nameof(FecalMattersBoost)), FecalMattersBoost),
            new(GetDescription(nameof(FecalMattersHighestGround)), FecalMattersHighestGround),

            // Flushed Away Areas
            new(GetDescription(nameof(FlushedAwayStartingArea)), FlushedAwayStartingArea),
            new(GetDescription(nameof(FlushedAwayCheckpointArea)), FlushedAwayCheckpointArea),
            new(GetDescription(nameof(FlushedAwayPathSurroundingStartingArea)), FlushedAwayPathSurroundingStartingArea),
            new(GetDescription(nameof(FlushedAwayPipeAboveStartingArea)), FlushedAwayPipeAboveStartingArea),
            new(GetDescription(nameof(FlushedAwayLedgeAboveStartingArea)), FlushedAwayLedgeAboveStartingArea),
            new(GetDescription(nameof(FlushedAwayPipeToUpperStartingArea)), FlushedAwayPipeToUpperStartingArea),
            new(GetDescription(nameof(FlushedAwayHighGroundAroundCheckpoint)), FlushedAwayHighGroundAroundCheckpoint),
            new(GetDescription(nameof(FlushedAwaySewageRamps)), FlushedAwaySewageRamps),
            new(GetDescription(nameof(FlushedAwayAfterSewageRamps)), FlushedAwayAfterSewageRamps),
            new(GetDescription(nameof(FlushedAwayBelowSewageRamps)), FlushedAwayBelowSewageRamps),
            new(GetDescription(nameof(FlushedAwayPathFromRampsToCentralDrain)), FlushedAwayPathFromRampsToCentralDrain),
            new(GetDescription(nameof(FlushedAwayGearPillar)), FlushedAwayGearPillar),
            new(GetDescription(nameof(FlushedAwayCentralDrain)), FlushedAwayCentralDrain),
            new(GetDescription(nameof(FlushedAwayCentralDrainArchway)), FlushedAwayCentralDrainArchway),
            new(GetDescription(nameof(FlushedAwayCentralDrainArchwayAccessible)), FlushedAwayCentralDrainArchwayAccessible),
            new(GetDescription(nameof(FlushedAwayCentralDrainWaterfallAccessible)), FlushedAwayCentralDrainWaterfallAccessible),
            new(GetDescription(nameof(FlushedAwayCentralDrainWaterfallAndArchwayAccessible)), FlushedAwayCentralDrainWaterfallAndArchwayAccessible),
            new(GetDescription(nameof(FlushedAwayCentralDrainBunny)), FlushedAwayCentralDrainBunny),
            new(GetDescription(nameof(FlushedAwayCentralDrainHighGround)), FlushedAwayCentralDrainHighGround),
            new(GetDescription(nameof(FlushedAwayAboveCentralDrain)), FlushedAwayAboveCentralDrain),
            new(GetDescription(nameof(FlushedAwayHiddenCoins)), FlushedAwayHiddenCoins),
            new(GetDescription(nameof(FlushedAwayOutOfBounds)), FlushedAwayOutOfBounds),

            // Maurizio's City Areas
            new(GetDescription(nameof(MauriziosCityStartingArea)), MauriziosCityStartingArea),
            new(GetDescription(nameof(MauriziosCitySpin)), MauriziosCitySpin),
            new(GetDescription(nameof(MauriziosCityExpert2)), MauriziosCityExpert2),
            new(GetDescription(nameof(MauriziosCityLowerHighGround)), MauriziosCityLowerHighGround),
            new(GetDescription(nameof(MauriziosCityRoofsUnderMaurizio)), MauriziosCityRoofsUnderMaurizio),
            new(GetDescription(nameof(MauriziosCityTrickierHighGround)), MauriziosCityTrickierHighGround),
            new(GetDescription(nameof(MauriziosCityMaurizioBuildingLower)), MauriziosCityMaurizioBuildingLower),
            new(GetDescription(nameof(MauriziosCityMaurizioBuildingMiddle)), MauriziosCityMaurizioBuildingMiddle),
            new(GetDescription(nameof(MauriziosCityMaurizioBuildingUpper)), MauriziosCityMaurizioBuildingUpper),
            new(GetDescription(nameof(MauriziosCityIslandNearHatWorld)), MauriziosCityIslandNearHatWorld),
            new(GetDescription(nameof(MauriziosCityExpert2RoofsUnderCheckpointBuilding)), MauriziosCityExpert2RoofsUnderCheckpointBuilding),
            new(GetDescription(nameof(MauriziosCityCheckpointBuildingOnUpperLevel)), MauriziosCityCheckpointBuildingOnUpperLevel),
            new(GetDescription(nameof(MauriziosCityLowerPlazaCenterBuilding)), MauriziosCityLowerPlazaCenterBuilding),
            new(GetDescription(nameof(MauriziosCityOrangeBlocksOnRedBeams)), MauriziosCityOrangeBlocksOnRedBeams),
            new(GetDescription(nameof(MauriziosCityFloatingOrangeBlockCloserCoins)), MauriziosCityFloatingOrangeBlockCloserCoins),
            new(GetDescription(nameof(MauriziosCityFloatingOrangeBlockCoins)), MauriziosCityFloatingOrangeBlockCoins),
            new(GetDescription(nameof(MauriziosCityFloatingOrangeBlockBunny)), MauriziosCityFloatingOrangeBlockBunny),
            new(GetDescription(nameof(MauriziosCityHatWorld)), MauriziosCityHatWorld),
            new(GetDescription(nameof(PurpleTunnel)), PurpleTunnel),

            // Crash Test Industries Areas
            new(GetDescription(nameof(CrashTestIndustriesStartingArea)), CrashTestIndustriesStartingArea),
            new(GetDescription(nameof(CrashTestIndustriesPipesAboveStartingArea)), CrashTestIndustriesPipesAboveStartingArea),
            new(GetDescription(nameof(CrashTestIndustriesLedgeBelowStart)), CrashTestIndustriesLedgeBelowStart),
            new(GetDescription(nameof(CrashTestIndustriesHatWorldHat)), CrashTestIndustriesHatWorldHat),
            new(GetDescription(nameof(CrashTestIndustriesPipesLeftOfFirstConveyor)), CrashTestIndustriesPipesLeftOfFirstConveyor),
            new(GetDescription(nameof(CrashTestIndustriesAfterFirstConveyorBelt)), CrashTestIndustriesAfterFirstConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesLeftBeforeSecondConveyorBelt)), CrashTestIndustriesLeftBeforeSecondConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesHighGroundLeftBeforeSecondConveyorBelt)), CrashTestIndustriesHighGroundLeftBeforeSecondConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesPipesRightOfSecondConveyorBelt)), CrashTestIndustriesPipesRightOfSecondConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesAfterSecondConveyorBelt)), CrashTestIndustriesAfterSecondConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesPlatformsAboveSecondCheckpointArea)), CrashTestIndustriesPlatformsAboveSecondCheckpointArea),
            new(GetDescription(nameof(CrashTestIndustriesWallPathwayRightOfSecondConveyorBelt)), CrashTestIndustriesWallPathwayRightOfSecondConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesPathAboveSecondConveyorBelt)), CrashTestIndustriesPathAboveSecondConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesHighDuctsRightOfStartingArea)), CrashTestIndustriesHighDuctsRightOfStartingArea),
            new(GetDescription(nameof(CrashTestIndustriesHigherPlatformsAboveSecondCheckpointArea)), CrashTestIndustriesHigherPlatformsAboveSecondCheckpointArea),
            new(GetDescription(nameof(CrashTestIndustriesOrangeBridgeLeftOfThirdConveyorBelt)), CrashTestIndustriesOrangeBridgeLeftOfThirdConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesAfterThirdConveyorBelt)), CrashTestIndustriesAfterThirdConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesHighGroundLeftAfterThirdConveyorBelt)), CrashTestIndustriesHighGroundLeftAfterThirdConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesHigherGroundLeftAfterThirdConveyorBelt)), CrashTestIndustriesHigherGroundLeftAfterThirdConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesPlatformRightAfterThirdConveyorBelt)), CrashTestIndustriesPlatformRightAfterThirdConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesSpiralPipeRightOfThirdConveyorBelt)), CrashTestIndustriesSpiralPipeRightOfThirdConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesThirdPlatformRightAfterThirdConveyorBelt)), CrashTestIndustriesThirdPlatformRightAfterThirdConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesUppermostPlatformsRightAfterThirdConveyorBelt)), CrashTestIndustriesUppermostPlatformsRightAfterThirdConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesHiddenCoinsAboveFinalConveyorBelt)), CrashTestIndustriesHiddenCoinsAboveFinalConveyorBelt),
            new(GetDescription(nameof(CrashTestIndustriesOrangeSwitchPlatform)), CrashTestIndustriesOrangeSwitchPlatform),
            new(GetDescription(nameof(CrashTestIndustriesFinalOrangeBridge)), CrashTestIndustriesFinalOrangeBridge),
            new(GetDescription(nameof(CrashTestIndustriesFinalArea)), CrashTestIndustriesFinalArea),
            new(GetDescription(nameof(CrashTestIndustriesHatWorld)), CrashTestIndustriesHatWorld),
            new(GetDescription(nameof(PipeZoneStartingArea)), PipeZoneStartingArea),
            new(GetDescription(nameof(PipeZoneFinalArea)), PipeZoneFinalArea),

            // Morio's Mind Areas
            new(GetDescription(nameof(MoriosMindStartingArea)), MoriosMindStartingArea),
            new(GetDescription(nameof(MoriosMindStartingAreaLaserRange)), MoriosMindStartingAreaLaserRange),
            new(GetDescription(nameof(MoriosMindLeftPathHigherGround)), MoriosMindLeftPathHigherGround),
            new(GetDescription(nameof(MoriosMindLeftPathHighestGround)), MoriosMindLeftPathHighestGround),
            new(GetDescription(nameof(MoriosMindLeftPath)), MoriosMindLeftPath),
            new(GetDescription(nameof(MoriosMindHighGroundNearStart)), MoriosMindHighGroundNearStart),
            new(GetDescription(nameof(MoriosMindRightPathHighestGround)), MoriosMindRightPathHighestGround),
            new(GetDescription(nameof(MoriosMindDreamingArea)), MoriosMindDreamingArea),
            new(GetDescription(nameof(MoriosMindTVs)), MoriosMindTVs),
            new(GetDescription(nameof(Dreaming)), Dreaming),

            // Ruined Observatory Areas
            new(GetDescription(nameof(ObservingStartingArea)), ObservingStartingArea),
            new(GetDescription(nameof(ObservingEntranceArchway)), ObservingEntranceArchway),
            new(GetDescription(nameof(ObservingLowWalls)), ObservingLowWalls),
            new(GetDescription(nameof(ObservingWallSectionNearCliff)), ObservingWallSectionNearCliff),
            new(GetDescription(nameof(ObservingWallSectionNearOcean)), ObservingWallSectionNearOcean),
            new(GetDescription(nameof(ObservingAwkwardlyPositionedWalls)), ObservingAwkwardlyPositionedWalls),
            new(GetDescription(nameof(ObservingWallTowers)), ObservingWallTowers),
            new(GetDescription(nameof(ObservingInsideTheWalls)), ObservingInsideTheWalls),
            new(GetDescription(nameof(ObservingCliffOutcrop)), ObservingCliffOutcrop),
            new(GetDescription(nameof(ObservingFlatTowersAboveCliffArea)), ObservingFlatTowersAboveCliffArea),
            new(GetDescription(nameof(ObservingTowerStructureAboveCliffArea)), ObservingTowerStructureAboveCliffArea),
            new(GetDescription(nameof(ObservingTowerHat)), ObservingTowerHat),
            new(GetDescription(nameof(ObservingGreenPlaceExitPlatform)), ObservingGreenPlaceExitPlatform),
            new(GetDescription(nameof(ObservingTowersOnTheGreenPlaceExitPlatform)), ObservingTowersOnTheGreenPlaceExitPlatform),
            new(GetDescription(nameof(ObservingBrokenBridge)), ObservingBrokenBridge),
            new(GetDescription(nameof(ObservingTelescopePlatform)), ObservingTelescopePlatform),
            new(GetDescription(nameof(ObservingRooftopArea)), ObservingRooftopArea),
            new(GetDescription(nameof(ObservingCastleRooftopLowerTowers)), ObservingCastleRooftopLowerTowers),
            new(GetDescription(nameof(ObservingCastleRooftopUpperTowers)), ObservingCastleRooftopUpperTowers),
            new(GetDescription(nameof(TheGreenPlaceLowerFloors)), TheGreenPlaceLowerFloors),
            new(GetDescription(nameof(TheGreenPlaceGroundFloorLeftBookcase)), TheGreenPlaceGroundFloorLeftBookcase),
            new(GetDescription(nameof(TheGreenPlaceGroundFloorRightBookcases)), TheGreenPlaceGroundFloorRightBookcases),
            new(GetDescription(nameof(TheGreenPlaceSecretLibrary)), TheGreenPlaceSecretLibrary),
            new(GetDescription(nameof(TheGreenPlaceSecretLibraryFirstBookcase)), TheGreenPlaceSecretLibraryFirstBookcase),
            new(GetDescription(nameof(TheGreenPlaceSecretLibraryHighGround)), TheGreenPlaceSecretLibraryHighGround),
            new(GetDescription(nameof(TheGreenPlaceMiddleFloors)), TheGreenPlaceMiddleFloors),
            new(GetDescription(nameof(TheGreenPlaceMiddleFloorsHighGround)), TheGreenPlaceMiddleFloorsHighGround),
            new(GetDescription(nameof(TheGreenPlaceUpperFloors)), TheGreenPlaceUpperFloors),
            new(GetDescription(nameof(TheGreenPlaceUpperFloorsHighGround)), TheGreenPlaceUpperFloorsHighGround),
            new(GetDescription(nameof(RooftopsStartingArea)), RooftopsStartingArea),
            new(GetDescription(nameof(RooftopsRoofInFrontOfStart)), RooftopsRoofInFrontOfStart),
            new(GetDescription(nameof(RooftopsHighGround)), RooftopsHighGround),
            new(GetDescription(nameof(RooftopsFinalCollapsingBridgeArea)), RooftopsFinalCollapsingBridgeArea),

            // Tosla HQ Areas
            new(GetDescription(nameof(AnticipationStartingArea)), AnticipationStartingArea),
            new(GetDescription(nameof(AnticipationBunnyPillar)), AnticipationBunnyPillar),
            new(GetDescription(nameof(AnticipationMoonCutsceneTrigger)), AnticipationMoonCutsceneTrigger),
            new(GetDescription(nameof(ToslaHQStartingArea)), ToslaHQStartingArea),
            new(GetDescription(nameof(ToslaHQBackCatwalkAboveStartingArea)), ToslaHQBackCatwalkAboveStartingArea),
            new(GetDescription(nameof(ToslaHQFrontCatwalksAboveStartingArea)), ToslaHQFrontCatwalksAboveStartingArea),
            new(GetDescription(nameof(ToslaHQLowerCatwalksInRoomLeftOfEntrance)), ToslaHQLowerCatwalksInRoomLeftOfEntrance),
            new(GetDescription(nameof(ToslaHQUpperCatwalksInRoomLeftOfEntrance)), ToslaHQUpperCatwalksInRoomLeftOfEntrance),
            new(GetDescription(nameof(ToslaHQHighGroundInRoomRightOfEntrance)), ToslaHQHighGroundInRoomRightOfEntrance),

            // The Moon Areas
            new(GetDescription(nameof(MoonStartingArea)), MoonStartingArea),

            // Rocket Areas
            new(GetDescription(nameof(RocketStartingArea)), RocketStartingArea),
            new(GetDescription(nameof(RocketBombeachArcadePizzaArea)), RocketBombeachArcadePizzaArea),
            new(GetDescription(nameof(RocketToslaOfficesArea)), RocketToslaOfficesArea),
            new(GetDescription(nameof(RocketGymGearsArea)), RocketGymGearsArea),
            new(GetDescription(nameof(RocketFlushedArea)), RocketFlushedArea),
            new(GetDescription(nameof(RocketFecalArea)), RocketFecalArea),
            new(GetDescription(nameof(RocketCityCrashMindArea)), RocketCityCrashMindArea),
            new(GetDescription(nameof(RocketGoldenPropeller)), RocketGoldenPropeller),
            new(GetDescription(nameof(RocketCoinsToFinalFloor)), RocketCoinsToFinalFloor),
            new(GetDescription(nameof(RocketToslaHQArea)), RocketToslaHQArea),
            new(GetDescription(nameof(RocketFinalFloorCheese)), RocketFinalFloorCheese),
            new(GetDescription(nameof(RocketMoonArea)), RocketMoonArea),
            new(GetDescription(nameof(LabMemoriesStartingArea)), LabMemoriesStartingArea),
            new(GetDescription(nameof(LabMemoriesFirstStep)), LabMemoriesFirstStep),
            new(GetDescription(nameof(LabMemoriesHighGround)), LabMemoriesHighGround),
            new(GetDescription(nameof(WelcomingClimbsStartingArea)), WelcomingClimbsStartingArea),
            new(GetDescription(nameof(WelcomingClimbsFirstGearArea)), WelcomingClimbsFirstGearArea),
            new(GetDescription(nameof(WelcomingClimbsSecondGearArea)), WelcomingClimbsSecondGearArea),
            new(GetDescription(nameof(BombitStartingArea)), BombitStartingArea),
            new(GetDescription(nameof(BombitOuterArea)), BombitOuterArea),
            new(GetDescription(nameof(ButtonsSmashingStartingArea)), ButtonsSmashingStartingArea),
            new(GetDescription(nameof(ButtonsSmashingButtons)), ButtonsSmashingButtons),
            new(GetDescription(nameof(ButtonsSmashingHatPlatform)), ButtonsSmashingHatPlatform),
            new(GetDescription(nameof(PepperoniStartingArea)), PepperoniStartingArea),
            new(GetDescription(nameof(PepperoniPizzaOvens)), PepperoniPizzaOvens),
            new(GetDescription(nameof(StealthyStartingArea)), StealthyStartingArea),
            new(GetDescription(nameof(StealthyHalfwayUp)), StealthyHalfwayUp),
            new(GetDescription(nameof(StealthyTopArea)), StealthyTopArea),
            new(GetDescription(nameof(PodiumStartingArea)), PodiumStartingArea),
            new(GetDescription(nameof(PodiumFirstGearPillar)), PodiumFirstGearPillar),
            new(GetDescription(nameof(PodiumHighGround)), PodiumHighGround),
            new(GetDescription(nameof(CostipationStartingArea)), CostipationStartingArea),
            new(GetDescription(nameof(CostipationRoadwayGearArea)), CostipationRoadwayGearArea),
            new(GetDescription(nameof(CostipationIslandGearArea)), CostipationIslandGearArea),
            new(GetDescription(nameof(CostipationHatArea)), CostipationHatArea),
            new(GetDescription(nameof(SmellySlimesStartingArea)), SmellySlimesStartingArea),
            new(GetDescription(nameof(SmellySlimesSidebars)), SmellySlimesSidebars),
            new(GetDescription(nameof(SmellySlimesHatArea)), SmellySlimesHatArea),
            new(GetDescription(nameof(SmellySlimesExit)), SmellySlimesExit),
            new(GetDescription(nameof(HeroicMovesStartingArea)), HeroicMovesStartingArea),
            new(GetDescription(nameof(HeroicMovesEnd)), HeroicMovesEnd),
            new(GetDescription(nameof(HeroicMovesBananaHatBeam)), HeroicMovesBananaHatBeam),
            new(GetDescription(nameof(ConveyorBeltsStartingArea)), ConveyorBeltsStartingArea),
            new(GetDescription(nameof(ConveyorBeltsPlatformAboveStartingArea)), ConveyorBeltsPlatformAboveStartingArea),
            new(GetDescription(nameof(ConveyorBeltsDuctsAboveStartingArea)), ConveyorBeltsDuctsAboveStartingArea),
            new(GetDescription(nameof(ConveyorBeltsLowerPath)), ConveyorBeltsLowerPath),
            new(GetDescription(nameof(ConveyorBeltsUpperPath)), ConveyorBeltsUpperPath),
            new(GetDescription(nameof(EyeSurgeryStartingArea)), EyeSurgeryStartingArea),
            new(GetDescription(nameof(EyeSurgeryFirstGear)), EyeSurgeryFirstGear),
            new(GetDescription(nameof(EyeSurgerySecondGear)), EyeSurgerySecondGear),
            new(GetDescription(nameof(MidAirStartingArea)), MidAirStartingArea),
            new(GetDescription(nameof(MidAirFirstTower)), MidAirFirstTower),
            new(GetDescription(nameof(MidAirUpperArea)), MidAirUpperArea),
            new(GetDescription(nameof(InfiltrationStartingArea)), InfiltrationStartingArea),
            new(GetDescription(nameof(InfiltrationMiddleLayer)), InfiltrationMiddleLayer),
            new(GetDescription(nameof(InfiltrationUpperLayer)), InfiltrationUpperLayer),
            new(GetDescription(nameof(InfiltrationLowerLayer)), InfiltrationLowerLayer),
            new(GetDescription(nameof(FarFarAwayStartingArea)), FarFarAwayStartingArea),
            new(GetDescription(nameof(FarFarAwayGearAreas)), FarFarAwayGearAreas),
            new(GetDescription(nameof(FarFarAwayHatPillar)), FarFarAwayHatPillar),

            // Baby Steps! Areas
            new(GetDescription(nameof(BabyStepsStartingArea)), BabyStepsStartingArea),
            new(GetDescription(nameof(BabyStepsMainArea)), BabyStepsMainArea),
            new(GetDescription(nameof(BabyStepsPillar)), BabyStepsPillar),

            // Getting Gud! Areas
            new(GetDescription(nameof(GettingGudStartingArea)), GettingGudStartingArea),
            new(GetDescription(nameof(GettingGudLowerSpikes)), GettingGudLowerSpikes),
            new(GetDescription(nameof(GettingGudMiddleFloor)), GettingGudMiddleFloor),
            new(GetDescription(nameof(GettingGudHighGround)), GettingGudHighGround),
            new(GetDescription(nameof(GettingGudInTheAir)), GettingGudInTheAir),

            // Pro Tricks! Areas
            new(GetDescription(nameof(ProTricksStartingArea)), ProTricksStartingArea),
            new(GetDescription(nameof(ProTricksFirstGapRamp)), ProTricksFirstGapRamp),
            new(GetDescription(nameof(ProTricksMiddleSection)), ProTricksMiddleSection),
            new(GetDescription(nameof(ProTricksFinalSection)), ProTricksFinalSection),

            // Special Areas
            new(GetDescription(nameof(PropellerHatPurchasable)), PropellerHatPurchasable),
            new(GetDescription(nameof(AnyHatWorld)), AnyHatWorld),
        ];

        public static Dictionary<string, Dictionary<string, string>> SpecialRules = new()
        {
            { nameof(Data.LevelId.Hub), HubSpecialRules },
            { nameof(Data.LevelId.L1_Bombeach), BombeachSpecialRules },
            { nameof(Data.LevelId.L2_PizzaTime), PizzaTimeSpecialRules },
            { nameof(Data.LevelId.L3_MoriosHome), MoriosIslandSpecialRules },
            { nameof(Data.LevelId.L4_ArcadePanik), ArcadePanikSpecialRules },
            { nameof(Data.LevelId.L5_ToslaOffices), ToslaOfficesSpecialRules },
            { nameof(Data.LevelId.L6_Gym), GymGearsSpecialRules },
            { nameof(Data.LevelId.L7_PoopWorld), FecalMattersSpecialRules },
            { nameof(Data.LevelId.L8_Sewers), FlushedAwaySpecialRules },
            { nameof(Data.LevelId.L9_City), MauriziosCitySpecialRules },
            { nameof(Data.LevelId.L10_CrashTestIndustries), CrashTestIndustriesSpecialRules },
            { nameof(Data.LevelId.L12_MoriosMind), MoriosMindSpecialRules },
            { nameof(Data.LevelId.L13_StarmanCastle), RuinedObservatorySpecialRules },
            { nameof(Data.LevelId.L16_Rocket), RocketSpecialRules },
            { nameof(Data.LevelId.L18_TimeAttack02), GettingGudSpecialRules },
            { nameof(Data.LevelId.L19_TimeAttack03), ProTricksSpecialRules },
        };

        public static Dictionary<string, List<Dictionary<string, string>>> PerLevelIDs = new()
        {
            {
                nameof(Data.LevelId.Hub),
                [
                    GrannysIslandStart,
                    GrannysIslandMoat,
                    GrannysIslandMain,
                    GrannysIslandPipeArea,
                    GrannysIslandBrokenPierShallow,
                    GrannysIslandBrokenPierDeep,
                    GrannysIslandLabHillHighGround,
                    GrannysIslandExpert1HighGround,
                    GrannysIslandExpert2HighGround,
                    GrannysIslandHighGround,
                    GrannysIslandInTheSky,
                    GrannysIslandRocketTopCoins,
                    GrannysIslandRocketTopGear,
                    GrannysIslandConstructionArch,
                    GrannysIslandOceanPillar,
                    GrannysIslandTowardsSewerIsland1,
                    GrannysIslandTowardsSewerIsland2,
                    GrannysIslandTowardsSewerIsland2Tree,
                    GrannysIslandSewerIsland,
                    GrannysIslandSewerIslandUpper,
                    GrannysIslandCloroPhilIsland,
                    GrannysIslandHighPillarByLab,
                    GrannysIslandCrashAgainIsland,
                    GrannysIslandCrashAgainRoof,

                    HubHatWorld,
                    HubLawFirm,
                    HubLawFirmJump,
                    HubCrashAgainStartingArea,
                    HubCrashAgainEnd,
                    HubIceCreamTruckBase,
                    HubIceCreamTruckHighGround,
                    HubPizzaOven,
                    HubPizzaOvenPillar,

                    MoriosLabGroundFloor,
                    MoriosWardrobe,
                    MoriosLabGroundFloorFirstWrench,
                    MoriosLabGroundFloorSecondWrench,
                    MoriosLabGroundFloorLowestBolt,
                    MoriosLabGroundFloorBolts,
                    MoriosLabGroundFloorArcadeGearAlcove,
                    MoriosLabGroundFloorOrangeBlocks,
                    MoriosLabBunnyLedge,
                    MoriosLabSecondFloor,
                    MoriosLabPsychoTaxi,
                    MoriosLabSecondFloorAboveDemoWall,
                    MoriosLabSecondFloorAfterDemoWall,
                    MoriosLabSecondFloorTrueDemoWall,
                    MoriosLabSecondFloorInTrueDemoWall,
                    MoriosLabSecondFloorAfterTrueDemoWall,
                    MoriosLabSecondFloorShortcutPipeFalling,
                    MoriosLabSecondFloorShortcutPipe,
                    MoriosLabPathToMoriosRoom,
                    MoriosLabMoriosRoomOutside,
                    MoriosLabMoriosRoomInside,
                    MoriosLabMoriosRoomInsideJump,
                    MoriosLabThirdFloor,
                    MoriosLabThirdFloorWrenchesLower,
                    MoriosLabThirdFloorWrenchesMiddle,
                    MoriosLabThirdFloorWrenchesUpperInTrueDemoWall,
                    MoriosLabThirdFloorWrenchesUpper,
                    MoriosLabThirdFloorGearWrench,
                    MoriosLabFourthFloor,
                    MoriosLabFourthFloorSpikyCliffs,
                    MoriosLabFourthFloorSpikyBunnyAlcove,
                    MoriosLabLedgeAboveMauriziosCity,
                    MoriosLabFifthFloorCrashTestArea,
                    MoriosLabFifthFloorMoriosMindArea,
                    MoriosLabFifthFloorDreamMachine,
                    MoriosLabFifthFloorRuinedObservatoryArea,
                    MoriosLabFifthFloorGoldenPropeller,
                    MoriosLabMiddleFloorsGoldenPropeller,
                    MoriosLabMiddleFloorsGoldenPropellerTwo,
                    MoriosLabFifthFloorShortcutPipe,
                    MoriosLabFifthFloorLowerLedge,
                    MoriosLabFifthToSixthFloorStair,
                    MoriosLabFifthFloorLowPillars,
                    MoriosLabFifthFloorHighPillars,
                    MoriosLabFinalFloor,
                    MoriosLabFinalFloorPipes,
                    MoriosLabFinalFloorBunnyShortcutUpper,
                    MoriosLabFinalFloorBunnyShortcutLower,
                    MoriosLabFinalFloorCatwalk,
                    MoriosLabOutOfBounds,

                    MoriosLabGroundFloorGoldenPropeller,
                ]
            },
            {
                nameof(Data.LevelId.L1_Bombeach),
                [
                    BombeachStartingArea,
                    BombeachEasyBombJumps,
                    BombeachExpert1BombJumps,
                    BombeachExpert2BombJumps,
                    BombeachJumpOrBoost,
                    BombeachDistantHighIslands,
                    BombeachOrangeBlockIsland,
                    BombeachBunnyPillar,
                    BombeachOrangeBlockBridge,
                    Cave,
                    BombeachHatWorld,
                ]
            },
            {
                nameof(Data.LevelId.L2_PizzaTime),
                [
                    PizzaTimeStartingArea,
                    PizzaTimeOilPumps,
                    PizzaTimeHouseOnFirstIsland,
                    PizzaTimeAccessibleLedges,
                    PizzaTimeLessAccessibleLedges,
                    PizzaTimeLedgeLeftOfFinalRoundabout,
                    PizzaTimeHighGround,
                    PizzaTimeSecondMainIslandMountainLow,
                    PizzaTimeSecondMainIslandMountain,
                    PizzaTimeBunnyIslandUpper,
                    PizzaTimeBunnyIslandLower,
                    PizzaTimeFloatingOrangeIsland,
                    PizzaTimeSpiresNearStart,
                    PizzaTimeUpperPizzaPath,
                    PizzaTimePizzaKing,
                    PizzaTimeOrangeBlockBridge,
                    PizzaTimeIslandAfterOrangeBlockBridge,

                    PizzaTimeHatWorld,

                    FourHundredDegrees,
                    SixHundredDegrees,
                    NineHundredDegrees,

                    PizzaTimeSewer,
                ]
            },
            {
                nameof(Data.LevelId.L3_MoriosHome),
                [
                    MoriosIslandStartingArea,
                    MoriosIslandFirstHurdle,
                    MoriosIslandLedgesAboveStart,
                    MoriosIslandHighGround,
                    MoriosIslandIslandNearMoriOTron,
                    MoriosIslandHomeIsland,
                    MoriosIslandLowStoneArch,
                    MoriosIslandFirstBunnyArch,
                    MoriosIslandSecondBunnyArch,
                    MoriosIslandCenterIsland,
                    MoriosIslandHighestGround,

                    MoriosHomeStartingArea,
                    MoriosHomeExpert2,
                    MoriosHomeHighGround,
                    MoriosHomeBeforeBedPillars,
                    MoriosHomeBedPillars,
                    MoriosHomeLoft,
                    MoriosHomeKitchen,
                    MoriosHomeKitchenExpert2,
                    MoriosHomeKitchenHighGround,

                    WeirdTunnelsEntrance,
                    WeirdTunnelsExpert2,
                    WeirdTunnelsExpert3,
                    WeirdTunnelsHighGround,
                ]
            },
            {
                nameof(Data.LevelId.L4_ArcadePanik),
                [
                    ArcadePlazaStartingArea,
                    ArcadePlazaOutskirts,

                    ArcadePanikHatWorld,

                    ArcadePanikStartingArea,
                    ArcadePanikBowlingAlleyLedge,
                    ArcadePanikExpert1Jump,
                    ArcadePanikPinballArea,
                    ArcadePanikRaceTrackArea,
                    ArcadePanikTirePillars,
                    ArcadePanikCliffAboveCrazyBallz,

                    FlipperStartingArea,
                    FlipperLaterArea,
                    FlipperUpperArea,
                ]
            },
            {
                nameof(Data.LevelId.L5_ToslaOffices),
                [
                    ToslaSquareStartingArea,
                    ToslaSquareToslaSign,
                    ToslaSquareLowerBuildings,
                    ToslaSquareMediumHighBuildings,
                    ToslaSquareHighGround,
                    ToslaSquareHighestGround,
                    ToslaOfficesGroundFloor,
                    ToslaOfficesSecondFloor,
                    ToslaOfficesThirdFloorStartingArea,
                    ToslaOfficesThirdFloorPostSpring,
                    ToslaOfficesFourthFloorStartingArea,
                    ToslaOfficesFourthFloorLedgeNearStart,
                    ToslaOfficesFourthFloorAfterLedge,
                    ToslaOfficesFourthFloorAfterGoldenSpring,
                    ToslaOfficesFourthFloorHighGround,
                    ToslaOfficesFifthFloorStartingArea,
                    ToslaOfficesFifthFloorGoldenSpringArea,
                    ToslaOfficesFifthFloorExitArea,
                    ToslaOfficesFinalFloorStartingArea,
                    ToslaOfficesFinalFloorBossFight,
                    ToslaOfficesEmployeesOnlyStartingArea,
                    ToslaOfficesEmployeesOnlyHigherGround,
                ]
            },
            {
                nameof(Data.LevelId.L6_Gym),
                [
                    GymGearsStartingArea,
                    GymGearsExpert1,
                    GymGearsExpert2,
                    GymGearsExpert2Boost,
                    GymGearsExpert3Boost,
                    GymGearsHiddenCoins,
                ]
            },
            {
                nameof(Data.LevelId.L7_PoopWorld),
                [
                    FecalMattersStartingArea,
                    FecalMattersRoundaboutHillTier1,
                    FecalMattersRoundaboutHillTier3,
                    FecalMattersBoostOrJump,
                    FecalMattersBoost,
                    FecalMattersHighestGround,
                ]
            },
            {
                nameof(Data.LevelId.L8_Sewers),
                [
                    FlushedAwayStartingArea,
                    FlushedAwayCheckpointArea,
                    FlushedAwayPathSurroundingStartingArea,
                    FlushedAwayPipeAboveStartingArea,
                    FlushedAwayLedgeAboveStartingArea,
                    FlushedAwayPipeToUpperStartingArea,
                    FlushedAwayHighGroundAroundCheckpoint,
                    FlushedAwaySewageRamps,
                    FlushedAwayAfterSewageRamps,
                    FlushedAwayBelowSewageRamps,
                    FlushedAwayPathFromRampsToCentralDrain,
                    FlushedAwayGearPillar,
                    FlushedAwayCentralDrain,
                    FlushedAwayCentralDrainArchway,
                    FlushedAwayCentralDrainArchwayAccessible,
                    FlushedAwayCentralDrainWaterfallAccessible,
                    FlushedAwayCentralDrainWaterfallAndArchwayAccessible,
                    FlushedAwayCentralDrainBunny,
                    FlushedAwayCentralDrainHighGround,
                    FlushedAwayAboveCentralDrain,
                    FlushedAwayHiddenCoins,
                    FlushedAwayOutOfBounds,
                ]
            },
            {
                nameof(Data.LevelId.L9_City),
                [
                    MauriziosCityStartingArea,
                    MauriziosCitySpin,
                    MauriziosCityExpert2,
                    MauriziosCityLowerHighGround,
                    MauriziosCityRoofsUnderMaurizio,
                    MauriziosCityTrickierHighGround,
                    MauriziosCityMaurizioBuildingLower,
                    MauriziosCityMaurizioBuildingMiddle,
                    MauriziosCityMaurizioBuildingUpper,
                    MauriziosCityIslandNearHatWorld,
                    MauriziosCityExpert2RoofsUnderCheckpointBuilding,
                    MauriziosCityCheckpointBuildingOnUpperLevel,
                    MauriziosCityLowerPlazaCenterBuilding,
                    MauriziosCityOrangeBlocksOnRedBeams,
                    MauriziosCityFloatingOrangeBlockCloserCoins,
                    MauriziosCityFloatingOrangeBlockCoins,
                    MauriziosCityFloatingOrangeBlockBunny,
                    MauriziosCityHatWorld,
                    PurpleTunnel,
                ]
            },
            {
                nameof(Data.LevelId.L10_CrashTestIndustries),
                [
                    CrashTestIndustriesStartingArea,
                    CrashTestIndustriesPipesAboveStartingArea,
                    CrashTestIndustriesLedgeBelowStart,
                    CrashTestIndustriesHatWorldHat,
                    CrashTestIndustriesPipesLeftOfFirstConveyor,
                    CrashTestIndustriesAfterFirstConveyorBelt,
                    CrashTestIndustriesLeftBeforeSecondConveyorBelt,
                    CrashTestIndustriesHighGroundLeftBeforeSecondConveyorBelt,
                    CrashTestIndustriesPipesRightOfSecondConveyorBelt,
                    CrashTestIndustriesAfterSecondConveyorBelt,
                    CrashTestIndustriesPlatformsAboveSecondCheckpointArea,
                    CrashTestIndustriesWallPathwayRightOfSecondConveyorBelt,
                    CrashTestIndustriesPathAboveSecondConveyorBelt,
                    CrashTestIndustriesHighDuctsRightOfStartingArea,
                    CrashTestIndustriesHigherPlatformsAboveSecondCheckpointArea,
                    CrashTestIndustriesOrangeBridgeLeftOfThirdConveyorBelt,
                    CrashTestIndustriesAfterThirdConveyorBelt,
                    CrashTestIndustriesHighGroundLeftAfterThirdConveyorBelt,
                    CrashTestIndustriesHigherGroundLeftAfterThirdConveyorBelt,
                    CrashTestIndustriesPlatformRightAfterThirdConveyorBelt,
                    CrashTestIndustriesSpiralPipeRightOfThirdConveyorBelt,
                    CrashTestIndustriesThirdPlatformRightAfterThirdConveyorBelt,
                    CrashTestIndustriesUppermostPlatformsRightAfterThirdConveyorBelt,
                    CrashTestIndustriesHiddenCoinsAboveFinalConveyorBelt,
                    CrashTestIndustriesOrangeSwitchPlatform,
                    CrashTestIndustriesFinalOrangeBridge,
                    CrashTestIndustriesFinalArea,
                    CrashTestIndustriesHatWorld,
                    PipeZoneStartingArea,
                    PipeZoneFinalArea,
                ]
            },
            {
                nameof(Data.LevelId.L12_MoriosMind),
                [
                    MoriosMindStartingArea,
                    MoriosMindStartingAreaLaserRange,
                    MoriosMindLeftPathHigherGround,
                    MoriosMindLeftPathHighestGround,
                    MoriosMindLeftPath,
                    MoriosMindHighGroundNearStart,
                    MoriosMindRightPathHighestGround,
                    MoriosMindDreamingArea,
                    MoriosMindTVs,
                    Dreaming,
                ]
            },
            {
                nameof(Data.LevelId.L13_StarmanCastle),
                [
                    ObservingStartingArea,
                    ObservingEntranceArchway,
                    ObservingLowWalls,
                    ObservingWallSectionNearCliff,
                    ObservingWallSectionNearOcean,
                    ObservingAwkwardlyPositionedWalls,
                    ObservingWallTowers,
                    ObservingInsideTheWalls,
                    ObservingCliffOutcrop,
                    ObservingFlatTowersAboveCliffArea,
                    ObservingTowerStructureAboveCliffArea,
                    ObservingTowerHat,
                    ObservingGreenPlaceExitPlatform,
                    ObservingTowersOnTheGreenPlaceExitPlatform,
                    ObservingBrokenBridge,
                    ObservingTelescopePlatform,
                    ObservingRooftopArea,
                    ObservingCastleRooftopLowerTowers,
                    ObservingCastleRooftopUpperTowers,
                    TheGreenPlaceLowerFloors,
                    TheGreenPlaceGroundFloorLeftBookcase,
                    TheGreenPlaceGroundFloorRightBookcases,
                    TheGreenPlaceSecretLibrary,
                    TheGreenPlaceSecretLibraryFirstBookcase,
                    TheGreenPlaceSecretLibraryHighGround,
                    TheGreenPlaceMiddleFloors,
                    TheGreenPlaceMiddleFloorsHighGround,
                    TheGreenPlaceUpperFloors,
                    TheGreenPlaceUpperFloorsHighGround,
                    RooftopsStartingArea,
                    RooftopsRoofInFrontOfStart,
                    RooftopsHighGround,
                    RooftopsFinalCollapsingBridgeArea,
                ]
            },
            {
                nameof(Data.LevelId.L14_ToslaHQ),
                [
                    AnticipationStartingArea,
                    AnticipationBunnyPillar,
                    AnticipationMoonCutsceneTrigger,
                    ToslaHQStartingArea,
                    ToslaHQBackCatwalkAboveStartingArea,
                    ToslaHQFrontCatwalksAboveStartingArea,
                    ToslaHQLowerCatwalksInRoomLeftOfEntrance,
                    ToslaHQUpperCatwalksInRoomLeftOfEntrance,
                    ToslaHQHighGroundInRoomRightOfEntrance,
                ]
            },
            {
                nameof(Data.LevelId.L15_Moon),
                [
                    MoonStartingArea,
                ]
            },
            {
                nameof(Data.LevelId.L16_Rocket),
                [
                    RocketStartingArea,
                    RocketBombeachArcadePizzaArea,
                    RocketToslaOfficesArea,
                    RocketGymGearsArea,
                    RocketFlushedArea,
                    RocketFecalArea,
                    RocketCityCrashMindArea,
                    RocketGoldenPropeller,
                    RocketCoinsToFinalFloor,
                    RocketToslaHQArea,
                    RocketFinalFloorCheese,
                    RocketMoonArea,
                    LabMemoriesStartingArea,
                    LabMemoriesFirstStep,
                    LabMemoriesHighGround,
                    WelcomingClimbsStartingArea,
                    WelcomingClimbsFirstGearArea,
                    WelcomingClimbsSecondGearArea,
                    BombitStartingArea,
                    BombitOuterArea,
                    ButtonsSmashingStartingArea,
                    ButtonsSmashingButtons,
                    ButtonsSmashingHatPlatform,
                    PepperoniStartingArea,
                    PepperoniPizzaOvens,
                    StealthyStartingArea,
                    StealthyHalfwayUp,
                    StealthyTopArea,
                    PodiumStartingArea,
                    PodiumFirstGearPillar,
                    PodiumHighGround,
                    CostipationStartingArea,
                    CostipationRoadwayGearArea,
                    CostipationIslandGearArea,
                    CostipationHatArea,
                    SmellySlimesStartingArea,
                    SmellySlimesSidebars,
                    SmellySlimesHatArea,
                    SmellySlimesExit,
                    HeroicMovesStartingArea,
                    HeroicMovesEnd,
                    HeroicMovesBananaHatBeam,
                    ConveyorBeltsStartingArea,
                    ConveyorBeltsPlatformAboveStartingArea,
                    ConveyorBeltsDuctsAboveStartingArea,
                    ConveyorBeltsLowerPath,
                    ConveyorBeltsUpperPath,
                    EyeSurgeryStartingArea,
                    EyeSurgeryFirstGear,
                    EyeSurgerySecondGear,
                    MidAirStartingArea,
                    MidAirFirstTower,
                    MidAirUpperArea,
                    InfiltrationStartingArea,
                    InfiltrationMiddleLayer,
                    InfiltrationUpperLayer,
                    InfiltrationLowerLayer,
                    FarFarAwayStartingArea,
                    FarFarAwayGearAreas,
                    FarFarAwayHatPillar,
                ]
            },
            {
                nameof(Data.LevelId.L17_TimeAttack01),
                [
                    BabyStepsStartingArea,
                    BabyStepsMainArea,
                    BabyStepsPillar,
                ]
            },
            {
                nameof(Data.LevelId.L18_TimeAttack02),
                [
                    GettingGudStartingArea,
                    GettingGudLowerSpikes,
                    GettingGudMiddleFloor,
                    GettingGudHighGround,
                    GettingGudInTheAir,
                ]
            },
            {
                nameof(Data.LevelId.L19_TimeAttack03),
                [
                    ProTricksStartingArea,
                    ProTricksFirstGapRamp,
                    ProTricksMiddleSection,
                    ProTricksFinalSection,
                ]
            },
        };

        public enum ConnectionType
        {
            Connection,
            Subwarp,
            Warp,
            MoriOTron,
            Cutscene,
        }

        public class RegionConnection
        {
            public string Name;
            public string DestinationRegion;
            public ConnectionType ConnectingType;
            public string Rules;

            public RegionConnection(string name, Dictionary<string, string> destinationRegion, ConnectionType type, string rules = "")
            {
                Name = name;
                DestinationRegion = KnownIDs.First(o => o.Item2.Equals(destinationRegion)).Item1;
                ConnectingType = type;
                Rules = rules;
            }

            public RegionConnection(string name, string destination, ConnectionType type, string rules = "")
            {
                Name = name;
                DestinationRegion = destination;
                ConnectingType = type;
                Rules = rules;
            }

            public RegionConnection(Dictionary<string, string> destinationRegion, string rules = "")
            {
                Name = string.Empty;
                DestinationRegion = KnownIDs.First(o => o.Item2.Equals(destinationRegion)).Item1;
                ConnectingType = ConnectionType.Connection;
                Rules = rules;
            }
        }

        public class RegionConnectionExit : RegionConnection
        {
            public string CorrespondingEntrance;

            public RegionConnectionExit(string name, string correspondingEntrance,
                Dictionary<string, string> destinationRegion, ConnectionType type, string rules = "") : base(name,
                destinationRegion, type, rules)
            {
                CorrespondingEntrance = correspondingEntrance;
            }
        }

        public static Dictionary<string, List<RegionConnection>> RegionConnections = new()
        {
            #region Hub Connections
            // Granny's Island
            {
                GetDescription(nameof(GrannysIslandStart)),
                [
                    new RegionConnection("Granny's Island - Morio's Lab Front Door", MoriosLabGroundFloor, ConnectionType.Subwarp, "LabKey"),
                    new RegionConnection(GrannysIslandMoat, "X2/OGI/J1/B1"),
                ]
            },
            {
                GetDescription(nameof(GrannysIslandMoat)),
                [
                    new RegionConnection("Granny's Island - Morio's Lab Back Door", MoriosLabGroundFloor, ConnectionType.Subwarp, "LabKey"),
                    new RegionConnection(GrannysIslandStart, "X1/OGI/J1/B1"),
                    new RegionConnection(GrannysIslandPipeArea, "J1/B1"),
                    new RegionConnection(GrannysIslandMain, "X3/OGI/J1/B1"),
                ]
            },
            {
                GetDescription(nameof(GrannysIslandMain)),
                [
                    new RegionConnection(GrannysIslandMoat),
                    new RegionConnection("Granny's Island - Beach Pipe", GrannysIslandPipeArea, ConnectionType.Subwarp),
                    new RegionConnection(GrannysIslandBrokenPierShallow, "X1+B1 | J1 | GP"),
                    new RegionConnection(GrannysIslandBrokenPierDeep, "X1+B2 | X1/B1 & J1 | GP | X-1+J2"),
                    new RegionConnection(GrannysIslandExpert1HighGround, "X1/J1/B1/GP"),
                    new RegionConnection(GrannysIslandExpert2HighGround, "X2/J1/B1/GP"),
                    new RegionConnection(GrannysIslandHighGround, "J1/B1/GP"),
                    new RegionConnection(GrannysIslandRocketTopCoins, "X1+Rocket+J1 & X3/GP"),
                    new RegionConnection(GrannysIslandRocketTopGear, "X-1+Rocket+B2 | Rocket+B1 & X1/GP | X3+B2+J1 | X3+B1+GP | X2+Rocket+GP+J1"),
                    new RegionConnection(GrannysIslandConstructionArch, "B1 | GP+J1"),
                    new RegionConnection(GrannysIslandOceanPillar, "B1 | X2/GP & OS | X2+J1 & X3/GP | X2+GP"),
                    new RegionConnection(GrannysIslandTowardsSewerIsland1, "B1 | GP+J1+OS | X1+GP | X2+J1"),
                    new RegionConnection(GrannysIslandTowardsSewerIsland2, "B1 & X2/OS/GP/J1 | X1+GP+OS"),
                    new RegionConnection(GrannysIslandCloroPhilIsland, "GP | B2 | X1 & B1/J2"),
                    new RegionConnection(GrannysIslandHighPillarByLab, "X2/GP/J1 & B1 | NSAR+X1+GP & X2/J1 | X1+GP+J2 | X3+J1"),
                    new RegionConnection(GrannysIslandCrashAgainIsland, "X1+B2+GP | X2+B2 & X3/J1 | X2+GP & X3/B1 | X3+J1"),
                    new RegionConnection(GrannysIslandCrashAgainRoof, "X2+GP & X3/B2 | GP+OS & X2/B1"),
                    new RegionConnection("Granny's Island - Law Firm Roof Entrance", HubLawFirm, ConnectionType.Subwarp),
                    new RegionConnection("Granny's Island - Pizza Oven Entrance", HubPizzaOven, ConnectionType.Subwarp, "PizzaKing"),
                    new RegionConnection("Granny's Island - Ice Cream Truck Entrance", HubIceCreamTruckBase, ConnectionType.Subwarp, "GelaToni"),
                    new RegionConnection("Granny's Island - Hat World Entrance", HubHatWorld, ConnectionType.Subwarp),
                    new RegionConnection("Granny's Island - Gym Gears Entrance", "{PORTAL}Gym Gears", ConnectionType.Warp, "PortalGymGears+GymKey"),
                    new RegionConnection(GrannysIslandSewerIsland, "X1+B2+J2+GP | X2+B2+J1 | X2+B1+GP"),
                    new RegionConnection("Granny's Island - Poop House", "{PORTAL}Fecal Matters", ConnectionType.Warp, "PortalFecalMatters+Doggo"),
                    new RegionConnection("Granny's Island - Mosk's Rocket Entrance", "{PORTAL}Mosk's Rocket", ConnectionType.Warp, "Rocket & X2/J2/B1/GP | X1+Rocket+J1"),
                    // Golden Propeller non-area rando rules. Expert 1 required to bring it through loading zones
                    new RegionConnection(MoriosLabGroundFloorGoldenPropeller, "X1+NSAR+GP+LabKey"),
                    new RegionConnection(HubLawFirmJump, "X1+NSAR+GP"),
                    new RegionConnection(HubIceCreamTruckHighGround, "X1+NSAR+GelaToni+GP"),
                ]
            },
            {
                GetDescription(nameof(GrannysIslandPipeArea)),
                [
                    new RegionConnection(GrannysIslandMain),
                    new RegionConnection("Granny's Island - Hillside Pipe", GrannysIslandMain, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(GrannysIslandBrokenPierShallow)),
                [
                    // Connections to other piers are handled by Granny's Island Main
                ]
            },
            {
                GetDescription(nameof(GrannysIslandBrokenPierDeep)),
                [
                    // Connections to other piers are handled by Granny's Island Main
                ]
            },
            {
                GetDescription(nameof(GrannysIslandLabHillHighGround)),
                [
                    new RegionConnection(GrannysIslandCrashAgainIsland, "OS"),
                    new RegionConnection(GrannysIslandMain),
                ]
            },
            {
                GetDescription(nameof(GrannysIslandExpert1HighGround)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(GrannysIslandExpert2HighGround)),
                [
                    new RegionConnection(GrannysIslandLabHillHighGround),
                ]
            },
            {
                GetDescription(nameof(GrannysIslandHighGround)),
                [
                    new RegionConnection(GrannysIslandInTheSky, "X1/J1/GP & B2 | X1+B1+GP | X2+J1+B1 | X3 & B1/J1"),
                ]
            },
            {
                GetDescription(nameof(GrannysIslandInTheSky)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(GrannysIslandRocketTopCoins)),
                [
                    new RegionConnection(GrannysIslandRocketTopGear, "X2+Rocket+J2"),
                ]
            },
            {
                GetDescription(nameof(GrannysIslandRocketTopGear)),
                [
                    new RegionConnection(GrannysIslandRocketTopCoins),
                    new RegionConnection(GrannysIslandTowardsSewerIsland1, "Rocket+B1"),
                    new RegionConnection(GrannysIslandTowardsSewerIsland2Tree, "Rocket+B1+GP"),
                ]
            },
            {
                GetDescription(nameof(GrannysIslandConstructionArch)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(GrannysIslandOceanPillar)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(GrannysIslandTowardsSewerIsland1)),
                [
                    new RegionConnection(GrannysIslandMain, "J1/B1"),
                    new RegionConnection(GrannysIslandTowardsSewerIsland2, "OS+GP"),
                ]
            },
            {
                GetDescription(nameof(GrannysIslandTowardsSewerIsland2)),
                [
                    new RegionConnection(GrannysIslandTowardsSewerIsland1, "OS+J1 | B1"),
                    new RegionConnection(GrannysIslandTowardsSewerIsland2Tree, "J1 | X1+B1"),
                    new RegionConnection(GrannysIslandSewerIsland, "OS/EarlySewer"),
                ]
            },
            {
                GetDescription(nameof(GrannysIslandTowardsSewerIsland2Tree)),
                [
                    new RegionConnection(GrannysIslandTowardsSewerIsland2),
                    new RegionConnection(GrannysIslandSewerIsland, "X3+B2 | X3+B1+J1"),
                ]
            },
            {
                GetDescription(nameof(GrannysIslandSewerIsland)),
                [
                    new RegionConnection(GrannysIslandTowardsSewerIsland2, "OS"),
                    new RegionConnection(GrannysIslandSewerIslandUpper, "X1/J1/B1"),
                    new RegionConnection("Granny's Island - Flushed Away Entrance", "{PORTAL}Flushed Away", ConnectionType.Warp, "PortalFlushedAway+SewerKey"),
                ]
            },
            {
                GetDescription(nameof(GrannysIslandSewerIslandUpper)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(GrannysIslandCloroPhilIsland)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(GrannysIslandHighPillarByLab)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(GrannysIslandCrashAgainIsland)),
                [
                    new RegionConnection("Granny's Island - Crash Again Entrance", HubCrashAgainStartingArea, ConnectionType.Subwarp, "FGU"),
                    new RegionConnection(GrannysIslandCrashAgainRoof, "J2 | X2+J1"),
                    new RegionConnection(GrannysIslandLabHillHighGround, "OS"),
                    new RegionConnection(GrannysIslandMain, "X3+B2+J1"),
                ]
            },
            {
                GetDescription(nameof(GrannysIslandCrashAgainRoof)),
                [
                    // Doesn't connect anywhere
                ]
            },
            // Granny's Island Subareas
            {
                GetDescription(nameof(HubLawFirm)),
                [
                    new RegionConnection("Law Firm - Exit", GrannysIslandMain, ConnectionType.Subwarp),
                    new RegionConnection(HubLawFirmJump, "J1 | X3+B1"),
                ]
            },
            {
                GetDescription(nameof(HubLawFirmJump)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(HubCrashAgainStartingArea)),
                [
                    new RegionConnection(HubCrashAgainEnd, "X1/PMB & X2/SP | PMJ"),
                    new RegionConnection("Crash Again - Exit", GrannysIslandMain, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(HubCrashAgainEnd)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(HubIceCreamTruckBase)),
                [
                    new RegionConnection("Ice Cream Truck - Exit", GrannysIslandMain, ConnectionType.Subwarp),
                    new RegionConnection(HubIceCreamTruckHighGround, "X2/B1/J2 | X1+J1"),
                ]
            },
            {
                GetDescription(nameof(HubIceCreamTruckHighGround)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(HubHatWorld)),
                [
                    new RegionConnection("Granny's Island Hat World - Exit", GrannysIslandMain, ConnectionType.Subwarp),
                    new RegionConnection(AnyHatWorld),
                ]
            },
            {
                GetDescription(nameof(HubPizzaOven)),
                [
                    new RegionConnection("Pizza Oven - Exit", GrannysIslandMain, ConnectionType.Subwarp),
                    new RegionConnection(HubPizzaOvenPillar, "X1/J1 & B2"),
                ]
            },
            {
                GetDescription(nameof(HubPizzaOvenPillar)),
                [
                    // Doesn't connect anywhere
                ]
            },
            // Morio's Lab
            {
                GetDescription(nameof(MoriosLabGroundFloorGoldenPropeller)),
                [
                    new RegionConnection(MoriosLabGroundFloorSecondWrench),
                    new RegionConnection(MoriosLabGroundFloorLowestBolt),
                    new RegionConnection(MoriosLabSecondFloor),
                    new RegionConnection(MoriosLabGroundFloorBolts, "X1/B1"),
                    new RegionConnection(MoriosLabPathToMoriosRoom, "X1"),
                    new RegionConnection(MoriosLabBunnyLedge, "X1 & X3/B1"),
                    new RegionConnection(MoriosLabSecondFloorAboveDemoWall, "X1 & B1/J2"),
                    new RegionConnection(MoriosLabThirdFloor, "FGU"),
                    new RegionConnection(MoriosLabThirdFloorWrenchesLower, "X2/B1 & FGU"),
                    new RegionConnection(MoriosLabThirdFloorWrenchesMiddle, "X2/B1 & FGU"),
                    new RegionConnection(MoriosLabThirdFloorWrenchesUpper, "X2/B1 & FGU"),
                    new RegionConnection(MoriosLabThirdFloorGearWrench, "X2/B1 & FGU"),
                    new RegionConnection(MoriosLabSecondFloorShortcutPipe, "X2 | X1+B1"),
                    new RegionConnection(MoriosLabFifthFloorCrashTestArea, "X3+OS+FGU"),
                    new RegionConnection(MoriosLabMiddleFloorsGoldenPropeller, "FGU+B1+Spike"),
                    new RegionConnection(MoriosLabMoriosRoomInsideJump, $"MorioHat+B1"),
                    new RegionConnection(MoriosLabMoriosRoomOutside, "X2"),
                    new RegionConnection(MoriosLabGroundFloorOrangeBlocks, "X2"),
                    new RegionConnection(MoriosLabGroundFloorArcadeGearAlcove, "X2"),
                    // Can get to fourth floor with only two golden propellers relatively easy, but lengthy reset
                    new RegionConnection(MoriosLabMiddleFloorsGoldenPropellerTwo, "X2+FGU+B1"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabGroundFloor)),
                [
                    new RegionConnection("Morio's Lab - Front Door", GrannysIslandStart, ConnectionType.Subwarp, "LabKey"),
                    new RegionConnection("Morio's Lab - Back Door", GrannysIslandMoat, ConnectionType.Subwarp, "LabKey"),
                    new RegionConnection("Morio's Lab - Wardrobe Entrance", MoriosWardrobe, ConnectionType.Subwarp, "WardrobeKey"),
                    new RegionConnection(MoriosLabGroundFloorOrangeBlocks, "B2"),
                    new RegionConnection(MoriosLabGroundFloorSecondWrench, "B1/J2"),
                    new RegionConnection(MoriosLabSecondFloor, "J1/B1"),
                    new RegionConnection(MoriosLabFifthFloorCrashTestArea, "NSOS+B2+J2+FGU | X1+B2+FGU & X2/J1"),
                    new RegionConnection("Morio's Lab - Morio's Home Portal", "{PORTAL}Morio's Home", ConnectionType.Warp, "PortalMorioHome"),
                    new RegionConnection("Morio's Lab - Bombeach Portal", "{PORTAL}Bombeach", ConnectionType.Warp, "PortalBombeach"),
                ]
            },
            {
                GetDescription(nameof(MoriosWardrobe)),
                [
                    new RegionConnection("Morio's Wardrobe - Exit", MoriosLabGroundFloor, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(MoriosLabGroundFloorFirstWrench)),
                [
                    new RegionConnection(MoriosLabGroundFloorSecondWrench, "J1"),
                    new RegionConnection(MoriosLabGroundFloor),
                ]
            },
            {
                GetDescription(nameof(MoriosLabGroundFloorSecondWrench)),
                [
                    new RegionConnection(MoriosLabGroundFloorFirstWrench),
                    new RegionConnection(MoriosLabGroundFloorBolts, "J1"),
                    new RegionConnection(MoriosLabGroundFloorOrangeBlocks, "J1+OS | J2"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabGroundFloorLowestBolt)),
                [
                    new RegionConnection(MoriosLabGroundFloorSecondWrench),
                    new RegionConnection(MoriosLabGroundFloorOrangeBlocks, "X1+B1"),
                    new RegionConnection(MoriosLabGroundFloorBolts, "X1+B1"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabGroundFloorBolts)),
                [
                    new RegionConnection(MoriosLabGroundFloorLowestBolt),
                    new RegionConnection(MoriosLabBunnyLedge, "J2 | X1+J1 | X2+B1"),
                    new RegionConnection(MoriosLabPathToMoriosRoom, "X1+J2"),
                    new RegionConnection(MoriosLabFifthFloorCrashTestArea, "X1+B1+FGU & X2/J1"),
                    new RegionConnection(MoriosLabGroundFloorArcadeGearAlcove, "J1/B1"),
                    new RegionConnection(MoriosLabSecondFloorShortcutPipe, "X3+B1 | X2+J1"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabGroundFloorArcadeGearAlcove)),
                [
                    new RegionConnection(MoriosLabThirdFloor, "X2+B1+OOB"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabGroundFloorOrangeBlocks)),
                [
                    new RegionConnection(MoriosLabFifthFloorCrashTestArea, "OS+J1+FGU | X2+OS+B1+FGU"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabBunnyLedge)),
                [
                    new RegionConnection(MoriosLabGroundFloorOrangeBlocks, "X1+J1"),
                    new RegionConnection(MoriosLabFifthFloorCrashTestArea, "X3+J1"),
                    new RegionConnection(MoriosLabOutOfBounds, "SCOOB"),
                    new RegionConnection(MoriosLabFourthFloor, "X3+OOB+B1"),
                    new RegionConnection(MoriosLabFinalFloorBunnyShortcutLower, "FGU & X2+J1 & X3/B1"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabSecondFloor)),
                [
                    new RegionConnection("Morio's Lab - Arcade Panik Portal", "{PORTAL}Arcade Panik", ConnectionType.Warp, "PortalArcadePanik"),
                    new RegionConnection(MoriosLabPathToMoriosRoom, "B1 | X1+J1"),
                    new RegionConnection(MoriosLabGroundFloor),
                    new RegionConnection(MoriosLabSecondFloorShortcutPipe, "X2+B1+J1 | X1+B2+J1 | X1+B1+J2"),
                    new RegionConnection(MoriosLabSecondFloorAfterDemoWall, "FGU"),
                    new RegionConnection(MoriosLabPsychoTaxi, "FGU | X1+OOB & X3/B1"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabPsychoTaxi)),
                [
                    new RegionConnection(MoriosLabSecondFloor, "FGU | X1+OOB+B1"),
                    new RegionConnection("Morio's Lab - Psycho Taxi Arcade Machine", "{PORTAL}Psycho Taxi", ConnectionType.Warp, "PsychoTaxi"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabSecondFloorAboveDemoWall)),
                [
                    new RegionConnection(MoriosLabSecondFloorAfterDemoWall),
                ]
            },
            {
                GetDescription(nameof(MoriosLabSecondFloorAfterDemoWall)),
                [
                    new RegionConnection(MoriosLabSecondFloor, "FGU"),
                    new RegionConnection(MoriosLabSecondFloorTrueDemoWall),
                    new RegionConnection("Morio's Lab - Pizza Time Portal", "{PORTAL}Pizza Time", ConnectionType.Warp, "PortalPizzaTime"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabSecondFloorTrueDemoWall)),
                [
                    new RegionConnection(MoriosLabSecondFloorInTrueDemoWall, "FGU"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabSecondFloorInTrueDemoWall)),
                [
                    new RegionConnection(MoriosLabSecondFloorAfterDemoWall),
                    new RegionConnection(MoriosLabSecondFloorAfterTrueDemoWall),
                    new RegionConnection(MoriosLabThirdFloorWrenchesLower, "X2+B1"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabSecondFloorAfterTrueDemoWall)),
                [
                    new RegionConnection(MoriosLabSecondFloorTrueDemoWall),
                    new RegionConnection(MoriosLabThirdFloor, "X2/J1/B1"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabSecondFloorShortcutPipeFalling)),
                [
                    new RegionConnection(MoriosLabSecondFloor),
                    new RegionConnection(MoriosLabSecondFloorShortcutPipe, "X1+J1"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabSecondFloorShortcutPipe)),
                [
                    new RegionConnection("Morio's Lab - Second Floor Shortcut Pipe", MoriosLabFifthFloorShortcutPipe, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(MoriosLabPathToMoriosRoom)),
                [
                    new RegionConnection(MoriosLabMoriosRoomOutside, "B1 | X3+J1"),
                    new RegionConnection(MoriosLabGroundFloorBolts, "B1/J1"),
                    new RegionConnection(MoriosLabThirdFloorWrenchesLower, "FGU+B2"),
                    new RegionConnection(MoriosLabThirdFloorWrenchesMiddle, "FGU+B2"),
                    new RegionConnection(MoriosLabThirdFloorWrenchesUpper, "FGU+B2"),
                    new RegionConnection(MoriosLabSecondFloorAboveDemoWall, "B2 | X2+B1 & X3+J1"),
                    new RegionConnection(MoriosLabSecondFloorAfterDemoWall, "J2 | X1 & B1/J1"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabMoriosRoomOutside)),
                [
                    new RegionConnection(MoriosLabGroundFloorSecondWrench),
                    new RegionConnection(MoriosLabMoriosRoomInside, $"MorioHat"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabMoriosRoomInside)),
                [
                    new RegionConnection(MoriosLabMoriosRoomInsideJump, "J1 | X2+B1")
                ]
            },
            {
                GetDescription(nameof(MoriosLabMoriosRoomInsideJump)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(MoriosLabThirdFloor)),
                [
                    new RegionConnection(MoriosLabThirdFloorWrenchesLower, "J1"),
                    new RegionConnection(MoriosLabFourthFloor, "Spike+B1 | X2+Spike+J1 | X3+J1"),
                    new RegionConnection(MoriosLabSecondFloorAfterTrueDemoWall),
                    new RegionConnection("Morio's Lab - Tosla's Offices Portal", "{PORTAL}Tosla's Offices", ConnectionType.Warp, "PortalToslaOffices"),
                    new RegionConnection("Morio's Lab - Baby Steps! TV", "{PORTAL}Baby Steps!", ConnectionType.Warp, "TT1"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabThirdFloorWrenchesLower)),
                [
                    new RegionConnection(MoriosLabThirdFloorWrenchesMiddle, "FGU+J1 | X2+FGU+B1"),
                    new RegionConnection(MoriosLabThirdFloorGearWrench, "J2 | X2+J1"),
                    new RegionConnection(MoriosLabThirdFloor),
                ]
            },
            {
                GetDescription(nameof(MoriosLabThirdFloorWrenchesMiddle)),
                [
                    new RegionConnection(MoriosLabThirdFloorWrenchesUpper, "J1 | X2+B1"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabThirdFloorWrenchesUpperInTrueDemoWall)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(MoriosLabThirdFloorWrenchesUpper)),
                [
                    new RegionConnection(MoriosLabThirdFloorGearWrench, "J1"),
                    new RegionConnection(MoriosLabThirdFloorWrenchesUpperInTrueDemoWall, "FGU"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabThirdFloorGearWrench)),
                [
                    new RegionConnection(MoriosLabThirdFloorWrenchesUpper, "J1"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabFourthFloor)),
                [
                    new RegionConnection(MoriosLabFourthFloorSpikyBunnyAlcove, "X3/Spike & J1"),
                    new RegionConnection(MoriosLabFifthFloorCrashTestArea, "B1/J1"),
                    new RegionConnection(MoriosLabLedgeAboveMauriziosCity, "J1"),
                    new RegionConnection(MoriosLabThirdFloor, "Spike"),
                    new RegionConnection(MoriosLabFourthFloorSpikyCliffs, "X3/Spike & J1 | X1+Spike+B2 | X2+Spike+B1 | X2+B2+J2"),
                    new RegionConnection("Morio's Lab - Getting Gud! TV", "{PORTAL}Getting Gud!", ConnectionType.Warp, "TT2"),
                    new RegionConnection("Morio's Lab - Maurizio's City Portal", "{PORTAL}Maurizio's City", ConnectionType.Warp, "PortalMauriziosCity"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabFourthFloorSpikyCliffs)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(MoriosLabFourthFloorSpikyBunnyAlcove)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(MoriosLabLedgeAboveMauriziosCity)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(MoriosLabFifthFloorCrashTestArea)),
                [
                    new RegionConnection("Morio's Lab - Crash Test Industries Portal", "{PORTAL}Crash Test Industries", ConnectionType.Warp, "PortalCrashTestIndustries"),
                    new RegionConnection(MoriosLabFifthFloorMoriosMindArea, "OS/J2 | X2+B1 | X3+J1"),
                    new RegionConnection(MoriosLabGroundFloorBolts, "B1/J1"),
                    new RegionConnection(MoriosLabFourthFloor),
                    new RegionConnection(MoriosLabSecondFloor, "FGU"),
                    new RegionConnection(MoriosLabGroundFloorLowestBolt, "FGU"),
                    new RegionConnection(MoriosLabGroundFloorOrangeBlocks, "FGU"),
                    new RegionConnection(MoriosLabGroundFloorSecondWrench, "FGU | X3+B1"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabFifthFloorMoriosMindArea)),
                [
                    new RegionConnection(MoriosLabFifthFloorRuinedObservatoryArea, "Password | X3+OOB+B1"),
                    new RegionConnection(MoriosLabFifthFloorDreamMachine, "Dream"),
                    new RegionConnection(MoriosLabFifthFloorCrashTestArea),
                    new RegionConnection("Morio's Lab - Pro Tricks! TV", "{PORTAL}Pro Tricks!", ConnectionType.Warp, "TT3"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabFifthFloorDreamMachine)),
                [
                    new RegionConnection("Morio's Lab - Morio's Mind Portal", "{PORTAL}Morio's Mind", ConnectionType.Warp, "PortalMoriosMind"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabFifthFloorRuinedObservatoryArea)),
                [
                    new RegionConnection(MoriosLabFifthFloorGoldenPropeller, "J1+GP"),
                    new RegionConnection(MoriosLabFifthFloorShortcutPipe, "J1+Password"),
                    new RegionConnection(MoriosLabFifthFloorLowerLedge, "B2 | X1/J1 & B1 | J2 | X1+J1"),
                    new RegionConnection(MoriosLabFifthFloorMoriosMindArea, "Password"),
                    new RegionConnection("Morio's Lab - Ruined Observatory Portal", "{PORTAL}Ruined Observatory", ConnectionType.Warp, "PortalRuinedObservatory"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabFifthFloorGoldenPropeller)),
                [
                    new RegionConnection(MoriosLabFifthToSixthFloorStair),
                    new RegionConnection(MoriosLabFifthFloorHighPillars),
                    new RegionConnection(MoriosLabFinalFloor),
                    new RegionConnection(MoriosLabMiddleFloorsGoldenPropeller, "Password"),
                    new RegionConnection(MoriosLabFifthFloorShortcutPipe, "Password"),
                    new RegionConnection(MoriosLabThirdFloor, "X3+NSAR+OOB+Password"),
                    new RegionConnection(MoriosLabFinalFloorBunnyShortcutUpper, "X1+B1 & X3/Password"), // Password typically required because shortcut pipe is covered by invisible blocks
                ]
            },
            {
                GetDescription(nameof(MoriosLabMiddleFloorsGoldenPropeller)),
                [
                    new RegionConnection(MoriosLabPathToMoriosRoom, "FGU"),
                    new RegionConnection(MoriosLabMoriosRoomOutside, "FGU"),
                    new RegionConnection(MoriosLabMoriosRoomInsideJump, $"FGU+MorioHat"),
                    new RegionConnection(MoriosLabThirdFloorWrenchesLower, "FGU/Spike"),
                    new RegionConnection(MoriosLabThirdFloorWrenchesMiddle, "FGU"),
                    new RegionConnection(MoriosLabThirdFloorWrenchesUpper, "Spike"),
                    new RegionConnection(MoriosLabThirdFloorGearWrench, "Spike"),
                    new RegionConnection(MoriosLabGroundFloorBolts, "FGU"),
                    new RegionConnection(MoriosLabGroundFloorArcadeGearAlcove, "FGU"),
                    new RegionConnection(MoriosLabGroundFloorGoldenPropeller, "FGU"),
                    new RegionConnection(MoriosLabMiddleFloorsGoldenPropellerTwo),
                ]
            },
            {
                GetDescription(nameof(MoriosLabMiddleFloorsGoldenPropellerTwo)),
                [
                    new RegionConnection(MoriosLabFourthFloorSpikyBunnyAlcove, "X3/Spike"),
                    new RegionConnection(MoriosLabFourthFloorSpikyCliffs, "Spike | X2+B1"),
                    new RegionConnection(MoriosLabFifthFloorGoldenPropeller, "Password"),
                    new RegionConnection(MoriosLabLedgeAboveMauriziosCity),
                ]
            },
            {
                GetDescription(nameof(MoriosLabFifthFloorShortcutPipe)),
                [
                    new RegionConnection(MoriosLabFifthFloorRuinedObservatoryArea, "Password"),
                    new RegionConnection("Morio's Lab - Fifth Floor Shortcut Pipe", MoriosLabSecondFloorShortcutPipeFalling, ConnectionType.Subwarp)
                ]
            },
            {
                GetDescription(nameof(MoriosLabFifthFloorLowerLedge)),
                [
                    new RegionConnection(MoriosLabFifthToSixthFloorStair, "J1 | X3+B1"),
                    new RegionConnection(MoriosLabFifthFloorLowPillars, "J1 | X1+B1"),
                    new RegionConnection(MoriosLabFinalFloorBunnyShortcutUpper, "X3+B1"),
                    new RegionConnection(MoriosLabFifthFloorRuinedObservatoryArea),
                ]
            },
            {
                GetDescription(nameof(MoriosLabFifthToSixthFloorStair)),
                [
                    new RegionConnection(MoriosLabFinalFloor, "J2 | X1+J1 | X3+B1"),
                    new RegionConnection(MoriosLabFifthFloorLowerLedge),
                ]
            },
            {
                GetDescription(nameof(MoriosLabFifthFloorLowPillars)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(MoriosLabFifthFloorHighPillars)),
                [
                    new RegionConnection(MoriosLabFifthFloorGoldenPropeller, "GP"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabFinalFloor)),
                [
                    new RegionConnection("Morio's Lab - Tosla HQ Portal", "{PORTAL}Tosla HQ", ConnectionType.Warp, "PortalToslaHQ"),
                    new RegionConnection("Morio's Lab - The Moon Portal", "{PORTAL}The Moon", ConnectionType.Warp, "PortalTheMoon"),
                    new RegionConnection(MoriosLabFifthFloorHighPillars, "J1 | X1+B1"),
                    new RegionConnection(MoriosLabFinalFloorPipes, "J1"),
                    new RegionConnection(MoriosLabFinalFloorCatwalk, "J2 | J1+X1"),
                    new RegionConnection(MoriosLabFifthToSixthFloorStair),
                ]
            },
            {
                GetDescription(nameof(MoriosLabFinalFloorPipes)),
                [
                    new RegionConnection(MoriosLabFinalFloorBunnyShortcutUpper),
                ]
            },
            {
                GetDescription(nameof(MoriosLabFinalFloorBunnyShortcutUpper)),
                [
                    new RegionConnection(MoriosLabFinalFloor),
                    new RegionConnection(MoriosLabFinalFloorBunnyShortcutLower),
                    new RegionConnection(MoriosLabFifthFloorLowPillars),
                ]
            },
            {
                GetDescription(nameof(MoriosLabFinalFloorBunnyShortcutLower)),
                [
                    new RegionConnection(MoriosLabFinalFloorBunnyShortcutUpper, "X2+J1 & X3/B1"),
                    new RegionConnection(MoriosLabGroundFloorFirstWrench, "FGU"),
                    new RegionConnection(MoriosLabBunnyLedge, "FGU"),
                    new RegionConnection(MoriosLabGroundFloorOrangeBlocks, "FGU"),
                    new RegionConnection(MoriosLabMoriosRoomOutside, "FGU+J1"),
                    new RegionConnection(MoriosLabOutOfBounds, "SCOOB"),
                ]
            },
            {
                GetDescription(nameof(MoriosLabFinalFloorCatwalk)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                // Current assumption is, for the most part, that if you can clip out of bounds you can clip back in
                // Hopefully this holds!
                GetDescription(nameof(MoriosLabOutOfBounds)),
                [
                    new RegionConnection(MoriosWardrobe, "X2 & X3/B1 & J1"),
                    new RegionConnection(MoriosLabGroundFloorSecondWrench),
                    new RegionConnection(MoriosLabMoriosRoomOutside),
                    new RegionConnection(MoriosLabMoriosRoomInside),
                    new RegionConnection(MoriosLabThirdFloor),
                    new RegionConnection(MoriosLabThirdFloorWrenchesLower),
                    new RegionConnection(MoriosLabThirdFloorGearWrench),
                    new RegionConnection(MoriosLabFourthFloor),
                    new RegionConnection(MoriosLabFourthFloorSpikyCliffs),
                    new RegionConnection(MoriosLabFifthFloorRuinedObservatoryArea),
                    new RegionConnection(MoriosLabFifthFloorLowPillars),
                    new RegionConnection(MoriosLabFinalFloorBunnyShortcutLower),
                ]
            },

            #endregion

            #region Morio's Island Connections

            {
                GetDescription(nameof(MoriosIslandStartingArea)),
                [
                    new RegionConnection(MoriosIslandFirstHurdle, "X2/J1/B1"),
                    new RegionConnection(MoriosIslandLedgesAboveStart, "X3/J1/B1"),
                ]
            },
            {
                GetDescription(nameof(MoriosIslandFirstHurdle)),
                [
                    new RegionConnection(MoriosIslandHighGround, "J1/B1"),
                    new RegionConnection(MoriosIslandIslandNearMoriOTron, "B1 | J1+X1"),
                ]
            },
            {
                GetDescription(nameof(MoriosIslandHighGround)),
                [
                    new RegionConnection(MoriosIslandHomeIsland),
                    new RegionConnection(MoriosIslandFirstBunnyArch, "X1/J1 & B2 | J1+X1+B1 | X2+B1"),
                    new RegionConnection(MoriosIslandSecondBunnyArch, "B2 | X2+B1 & X3/J1 | X3+J1"),
                    new RegionConnection(MoriosIslandCenterIsland, "X1+B1 & J1/X2 | J2+X2 | B2 & J1/X1"),
                    new RegionConnection(MoriosIslandHighestGround, "B2 | J2+X1 | X2+J1 & X3/B1"),

                    new RegionConnection(PropellerHatPurchasable),
                ]
            },
            {
                GetDescription(nameof(MoriosIslandHomeIsland)),
                [
                    new RegionConnection(MoriosIslandStartingArea, "J1/B1"),
                    new RegionConnection(MoriosIslandLowStoneArch, "B1 | X1+J1"),
                    new RegionConnection("Morio's Island - Morio's Garage", MoriosHomeStartingArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(MoriosIslandLowStoneArch)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(MoriosIslandFirstBunnyArch)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(MoriosIslandSecondBunnyArch)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(MoriosIslandCenterIsland)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(MoriosIslandHighestGround)),
                [
                    new RegionConnection(MoriosIslandCenterIsland), // A move is needed for low expert level, but implied
                ]
            },
            {
                GetDescription(nameof(MoriosHomeStartingArea)),
                [
                    new RegionConnection(MoriosHomeExpert2, "X2/J1/B1"),
                    new RegionConnection(MoriosHomeHighGround, "J1/B1"),
                    new RegionConnection(MoriosHomeLoft, "B2 & X2/J2 | X1+J2 | X1+B2+J1 | X3+B1+J1"),
                    new RegionConnection(MoriosHomeKitchen, "SP/SCOOB"),
                    new RegionConnection("Morio's Home - Door in Bedroom", WeirdTunnelsEntrance, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(MoriosHomeExpert2)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(MoriosHomeHighGround)),
                [
                    new RegionConnection(MoriosHomeBeforeBedPillars, "X1/B1/J2"),
                ]
            },
            {
                GetDescription(nameof(MoriosHomeBeforeBedPillars)),
                [
                    new RegionConnection(MoriosHomeStartingArea),
                    new RegionConnection(MoriosHomeBedPillars, "B2 & X1/J1 | X3+J1 | X1+B1 & X2/J1"),
                ]
            },
            {
                GetDescription(nameof(MoriosHomeBedPillars)),
                [
                    new RegionConnection("Morio's Home - Morio's Lab Portal", "{RETURNPORTAL}", ConnectionType.Warp),
                ]
            },
            {
                GetDescription(nameof(MoriosHomeLoft)),
                [
                    new RegionConnection(MoriosHomeKitchenHighGround),
                ]
            },
            {
                GetDescription(nameof(MoriosHomeKitchen)),
                [
                    new RegionConnection(MoriosHomeKitchenExpert2, "X2/B1/J1"),
                    new RegionConnection(MoriosHomeKitchenHighGround, "J1 | X1+B2 | X2+B1"),
                ]
            },
            {
                GetDescription(nameof(MoriosHomeKitchenExpert2)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(MoriosHomeKitchenHighGround)),
                [
                    new RegionConnection(MoriosHomeKitchen),
                ]
            },
            {
                GetDescription(nameof(WeirdTunnelsEntrance)),
                [
                    new RegionConnection(WeirdTunnelsExpert2, "X2/B1/J1"),
                ]
            },
            {
                GetDescription(nameof(WeirdTunnelsExpert2)),
                [
                    new RegionConnection(WeirdTunnelsExpert3, "X3/B1/J1"),
                ]
            },
            {
                GetDescription(nameof(WeirdTunnelsExpert3)),
                [
                    new RegionConnection(WeirdTunnelsHighGround, "B1/J1"),
                ]
            },
            {
                GetDescription(nameof(WeirdTunnelsHighGround)),
                [
                    // Doesn't connect anywhere
                ]
            },

            #endregion

            #region Bombeach Connections

            {
                GetDescription(nameof(BombeachStartingArea)),
                [
                    new RegionConnection("Bombeach - Morio's Lab Portal", "{RETURNPORTAL}", ConnectionType.Warp),
                    new RegionConnection(BombeachEasyBombJumps),
                    new RegionConnection(BombeachExpert1BombJumps, "X1"),
                    new RegionConnection(BombeachExpert2BombJumps, "X2"),
                    new RegionConnection(BombeachJumpOrBoost, "J1/B1"),
                    new RegionConnection("Bombeach - Cave Entrance", Cave, ConnectionType.Subwarp),
                    new RegionConnection("Bombeach - Hat World Entrance", BombeachHatWorld, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(BombeachEasyBombJumps)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(BombeachExpert1BombJumps)),
                [
                    // Doesn't connect anywhere
                    new RegionConnection(BombeachOrangeBlockBridge, "OS/X3"),
                ]
            },
            {
                GetDescription(nameof(BombeachJumpOrBoost)),
                [
                    new RegionConnection(BombeachExpert1BombJumps),
                    new RegionConnection(BombeachExpert2BombJumps),
                    new RegionConnection(BombeachOrangeBlockBridge),
                    new RegionConnection(BombeachDistantHighIslands, "X1+J1 | J2 | B1"),
                ]
            },
            {
                GetDescription(nameof(BombeachDistantHighIslands)),
                [
                    new RegionConnection(BombeachOrangeBlockIsland, "B2"),
                    new RegionConnection(BombeachBunnyPillar, "B1+J1 | X3 & J1/B1"),
                ]
            },
            {
                GetDescription(nameof(BombeachOrangeBlockIsland)),
                [
                    new RegionConnection(BombeachBunnyPillar),
                ]
            },
            {
                GetDescription(nameof(BombeachBunnyPillar)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(BombeachOrangeBlockBridge)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(Cave)),
                [
                    new RegionConnection("Cave - Cave Exit", BombeachStartingArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(BombeachHatWorld)),
                [
                    new RegionConnection("Bombeach Hat World - Exit", BombeachStartingArea, ConnectionType.Subwarp),
                    new RegionConnection(AnyHatWorld),
                ]
            },

            #endregion

            #region Arcade Panik Connections

            {
                GetDescription(nameof(ArcadePlazaStartingArea)),
                [
                    new RegionConnection(ArcadePlazaOutskirts, "J1 | X3+B1"),
                    new RegionConnection("Arcade Plaza - Hat World Entrance", ArcadePanikHatWorld, ConnectionType.Subwarp),
                    new RegionConnection("Arcade Plaza - Arcade Panik Entrance", ArcadePanikStartingArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(ArcadePlazaOutskirts)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(ArcadePanikHatWorld)),
                [
                    new RegionConnection("Arcade Panik Hat World - Exit", ArcadePlazaStartingArea, ConnectionType.Subwarp),
                    new RegionConnection(AnyHatWorld),
                ]
            },
            {
                GetDescription(nameof(ArcadePanikStartingArea)),
                [
                    new RegionConnection("Arcade Panik - Exit", ArcadePlazaStartingArea, ConnectionType.Subwarp),
                    new RegionConnection(ArcadePanikBowlingAlleyLedge, "J2 | X1 & J1/B1"),
                    new RegionConnection(ArcadePanikExpert1Jump, "X1/J1"),
                    new RegionConnection(ArcadePanikPinballArea, "B2 & X1/J1 | X2+B1 & X3/J1 | X3+J1"),
                    new RegionConnection(ArcadePanikCliffAboveCrazyBallz, "B2 | X1 & B1/J2 | X2+J1"),
                ]
            },
            {
                GetDescription(nameof(ArcadePanikExpert1Jump)),
                [
                    // Doesn't Connect Anywhere
                ]
            },
            {
                GetDescription(nameof(ArcadePanikPinballArea)),
                [
                    new RegionConnection(ArcadePanikStartingArea),
                    new RegionConnection(ArcadePanikRaceTrackArea, "B1 | X2+J2"),
                    new RegionConnection("Arcade Panik - Pinball Entrance", FlipperStartingArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(ArcadePanikRaceTrackArea)),
                [
                    new RegionConnection(ArcadePanikTirePillars, "X1/B1 & J1 | J2 | X2+B2 | X3+B1")
                ]
            },
            {
                GetDescription(nameof(ArcadePanikTirePillars)),
                [
                    // Doesn't Connect Anywhere
                ]
            },
            {
                GetDescription(nameof(FlipperStartingArea)),
                [
                    new RegionConnection("Flipper - Fall in Starting Area Pit", ArcadePanikPinballArea, ConnectionType.Subwarp),
                    new RegionConnection(FlipperLaterArea, "B1 | X1+J1"),
                    new RegionConnection(FlipperUpperArea, "X1+B2+OOB | X2+B1+OOB"),
                ]
            },
            {
                GetDescription(nameof(FlipperLaterArea)),
                [
                    new RegionConnection(FlipperUpperArea, "J2"),   // Inherently expert only
                    new RegionConnection("Flipper - Pipe After Ramps", ArcadePanikPinballArea, ConnectionType.Subwarp),
                    new RegionConnection("Flipper - Pipe After Bumper Bounces", ArcadePanikPinballArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(FlipperUpperArea)),
                [
                    // Doesn't Connect Anywhere
                ]
            },

            #endregion

            #region Pizza Time Connections

            {
                GetDescription(nameof(PizzaTimeStartingArea)),
                [
                    new RegionConnection("Pizza Time - Morio's Lab Portal Near Hat World", "{RETURNPORTAL}", ConnectionType.Warp),
                    new RegionConnection("Pizza Time - Morio's Lab Portal Near Pizza King", "{RETURNPORTAL}", ConnectionType.Warp),
                    new RegionConnection("Pizza Time - Hat World Entrance", PizzaTimeHatWorld, ConnectionType.Subwarp),
                    new RegionConnection("Pizza Time - 400° Oven", FourHundredDegrees, ConnectionType.Subwarp),
                    new RegionConnection("Pizza Time - 600° Oven", SixHundredDegrees, ConnectionType.Subwarp),
                    new RegionConnection("Pizza Time - 900° Oven", NineHundredDegrees, ConnectionType.Subwarp),
                    new RegionConnection("Pizza Time - Sewer Entrance", PizzaTimeSewer, ConnectionType.Subwarp, "X1/B1/J1"),
                    new RegionConnection(PizzaTimeOilPumps, "SP"),
                    new RegionConnection(PizzaTimeHouseOnFirstIsland, "X3/J1/B1"),
                    new RegionConnection(PizzaTimeSpiresNearStart, "B1 & X2/J1 | X2+J1"),
                    new RegionConnection(PizzaTimeAccessibleLedges, "X1/J1/B1"),
                    new RegionConnection(PizzaTimeLessAccessibleLedges, "X2/J1/B1"),
                    new RegionConnection(PizzaTimeOrangeBlockBridge, "OS"),
                    new RegionConnection(PizzaTimeLedgeLeftOfFinalRoundabout, "X1+NHPR | X2/J1/B1"),
                    new RegionConnection(PizzaTimeSecondMainIslandMountainLow, "X3/J1/B1"),
                    new RegionConnection(PizzaTimeHighGround, "J1/B1"),
                    new RegionConnection(PizzaTimeBunnyIslandUpper, "NOS+B2+J2 | X1+J2 | X2+J1"),
                    new RegionConnection(PizzaTimeFloatingOrangeIsland, "B2 & X1/OS | B1+J1+OS | NOS+B2+J1 | X2+B1 & NOS/X3"),
                    new RegionConnection(PizzaTimePizzaKing, "Pizza"),
                ]
            },
            {
                GetDescription(nameof(PizzaTimeOilPumps)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(PizzaTimeHouseOnFirstIsland)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(PizzaTimeAccessibleLedges)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(PizzaTimeLessAccessibleLedges)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(PizzaTimeHighGround)),
                [
                    new RegionConnection(PizzaTimeUpperPizzaPath, "X1/B1/J2"),
                    new RegionConnection(PizzaTimeBunnyIslandLower, "X2+B1"),
                ]
            },
            {
                GetDescription(nameof(PizzaTimeSecondMainIslandMountainLow)),
                [
                    new RegionConnection(PizzaTimeSecondMainIslandMountain, "B1 | X1+J1"),
                ]
            },
            {
                GetDescription(nameof(PizzaTimeSecondMainIslandMountain)),
                [
                    new RegionConnection(PizzaTimeIslandAfterOrangeBlockBridge, "NOS/X1 & B2 & X1/J1 | X2+B1 & X3/J1 | X3+J1"),
                    new RegionConnection(PizzaTimeOrangeBlockBridge, "X3 & B1/J1"),
                ]
            },
            {
                GetDescription(nameof(PizzaTimeOrangeBlockBridge)),
                [
                    new RegionConnection(PizzaTimeIslandAfterOrangeBlockBridge, "OS"),
                ]
            },
            {
                GetDescription(nameof(PizzaTimeIslandAfterOrangeBlockBridge)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(PizzaTimeLedgeLeftOfFinalRoundabout)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(PizzaTimeUpperPizzaPath)),
                [
                    new RegionConnection(PizzaTimePizzaKing, "NoPizza"),
                ]
            },
            {
                GetDescription(nameof(PizzaTimePizzaKing)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(PizzaTimeBunnyIslandLower)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(PizzaTimeBunnyIslandUpper)),
                [
                    new RegionConnection(PizzaTimeBunnyIslandLower)
                ]
            },
            {
                GetDescription(nameof(PizzaTimeFloatingOrangeIsland)),
                [
                    new RegionConnection(PizzaTimeBunnyIslandUpper, "OS+B1"),
                ]
            },
            {
                GetDescription(nameof(PizzaTimeHatWorld)),
                [
                    new RegionConnection("Pizza Time Hat World - Exit", PizzaTimeStartingArea, ConnectionType.Subwarp),
                    new RegionConnection(AnyHatWorld),
                ]
            },
            {
                GetDescription(nameof(FourHundredDegrees)),
                [
                    new RegionConnection("400° - Exit", PizzaTimeStartingArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(SixHundredDegrees)),
                [
                    new RegionConnection("600° - Exit", PizzaTimeStartingArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(NineHundredDegrees)),
                [
                    new RegionConnection("900° - Exit", PizzaTimeStartingArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(PizzaTimeSewer)),
                [
                    new RegionConnection("Pizza Time Sewer - Exit", PizzaTimeStartingArea, ConnectionType.Subwarp)
                ]
            },

            #endregion

            #region Tosla's Offices

            {
                GetDescription(nameof(ToslaSquareStartingArea)),
                [
                    new RegionConnection("Tosla Square - Morio's Lab Portal", "{RETURNPORTAL}", ConnectionType.Warp),
                    new RegionConnection("Tosla Square - Tosla Offices Entrance", ToslaOfficesGroundFloor, ConnectionType.Subwarp),
                    new RegionConnection(ToslaSquareToslaSign, "J1/B1"),
                    new RegionConnection(ToslaSquareLowerBuildings, "B1 | X2+J2 | X3+J1"),
                ]
            },
            {
                GetDescription(nameof(ToslaSquareToslaSign)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(ToslaSquareLowerBuildings)),
                [
                    new RegionConnection(ToslaSquareMediumHighBuildings, "B1/J2 | X3+J1"),
                    new RegionConnection(ToslaSquareHighGround, "X3+J1"),
                ]
            },
            {
                GetDescription(nameof(ToslaSquareMediumHighBuildings)),
                [
                    new RegionConnection(ToslaSquareHighGround, "B1"),
                ]
            },
            {
                GetDescription(nameof(ToslaSquareHighGround)),
                [
                    // X2 still implies B1 or J1 here
                    new RegionConnection(ToslaSquareHighestGround, "X2/B2"),
                ]
            },
            {
                GetDescription(nameof(ToslaSquareHighestGround)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesGroundFloor)),
                [
                    new RegionConnection("Tosla Offices (Ground Floor) - Exit", ToslaSquareStartingArea, ConnectionType.Subwarp),
                    new RegionConnection("Tosla Offices (Ground Floor) - Elevator", ToslaOfficesSecondFloor, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesSecondFloor)),
                [
                    new RegionConnection("Tosla Offices (Second Floor) - Down Elevator", ToslaOfficesGroundFloor, ConnectionType.Subwarp),
                    new RegionConnection("Tosla Offices (Second Floor) - Up Elevator", ToslaOfficesThirdFloorStartingArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesThirdFloorStartingArea)),
                [
                    new RegionConnection("Tosla Offices (Third Floor) - Down Elevator", ToslaOfficesSecondFloor, ConnectionType.Subwarp),
                    new RegionConnection(ToslaOfficesThirdFloorPostSpring, "X2/GST/PMJ"),
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesThirdFloorPostSpring)),
                [
                    new RegionConnection(ToslaOfficesThirdFloorStartingArea),
                    new RegionConnection("Tosla Offices (Third Floor) - Up Elevator", ToslaOfficesFourthFloorStartingArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesFourthFloorStartingArea)),
                [
                    new RegionConnection("Tosla Offices (Fourth Floor) - Down Elevator", ToslaOfficesThirdFloorPostSpring, ConnectionType.Subwarp),
                    new RegionConnection(ToslaOfficesFourthFloorLedgeNearStart, "PMB/PMJ"),
                    new RegionConnection(ToslaOfficesFourthFloorAfterLedge, "X2/J1/PMJ/PMB"),
                    new RegionConnection(ToslaOfficesFourthFloorHighGround, "J1+PMB"),
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesFourthFloorLedgeNearStart)),
                [
                    // No connections.
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesFourthFloorAfterLedge)),
                [
                    new RegionConnection(ToslaOfficesFourthFloorStartingArea),
                    new RegionConnection(ToslaOfficesFourthFloorHighGround, "X1+PMB"),
                    new RegionConnection(ToslaOfficesFourthFloorAfterGoldenSpring, "GST/PMJ | X2 & PW/OOB"),
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesFourthFloorHighGround)),
                [
                    new RegionConnection(ToslaOfficesFourthFloorAfterGoldenSpring, "X1+PMB"), // PMJ also works but is covered by other rules
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesFourthFloorAfterGoldenSpring)),
                [
                    new RegionConnection(ToslaOfficesFourthFloorAfterLedge),
                    new RegionConnection(ToslaOfficesFourthFloorHighGround, "PMJ"),
                    new RegionConnection("Tosla Offices (Fourth Floor) - Up Elevator", ToslaOfficesFifthFloorStartingArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesFifthFloorStartingArea)),
                [
                    new RegionConnection("Tosla Offices (Fifth Floor) - Down Elevator", ToslaOfficesFourthFloorAfterGoldenSpring, ConnectionType.Subwarp),
                    new RegionConnection("Tosla Offices (Fifth Floor) - Employees Only Door", ToslaOfficesEmployeesOnlyStartingArea, ConnectionType.Subwarp, "EmployeeHat | X1+OOB+B1+J1 & X2/B2"),
                    new RegionConnection(ToslaOfficesFifthFloorGoldenSpringArea, "X3/GST/PMJ"),
                    new RegionConnection(ToslaOfficesFifthFloorExitArea, "SpikeT | X2+PMB | X1+PMJ"),
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesFifthFloorGoldenSpringArea)),
                [
                    // No connections. Connection to the exit area is done from starting area.
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesFifthFloorExitArea)),
                [
                    new RegionConnection(ToslaOfficesFifthFloorStartingArea),
                    new RegionConnection("Tosla Offices (Fifth Floor) - Up Elevator", ToslaOfficesFinalFloorStartingArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesFinalFloorStartingArea)),
                [
                    new RegionConnection(ToslaOfficesFinalFloorBossFight, "X1/GST"),
                    new RegionConnection("Tosla Offices (Final Floor) - Elevator", ToslaOfficesFifthFloorExitArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesFinalFloorBossFight)),
                [
                    new RegionConnection("Tosla Offices (Final Floor) - Boss Fight Ending Cutscene", "{RETURNPORTAL}", ConnectionType.Warp),
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesEmployeesOnlyStartingArea)),
                [
                    new RegionConnection("Tosla Offices (Employees Only) - Exit", ToslaOfficesFifthFloorStartingArea, ConnectionType.Subwarp),
                    new RegionConnection(ToslaOfficesEmployeesOnlyHigherGround, "PMB/PMJ"),
                ]
            },
            {
                GetDescription(nameof(ToslaOfficesEmployeesOnlyHigherGround)),
                [
                    // No connections
                ]
            },

            #endregion

            #region Gym Gears Connections

            {
                GetDescription(nameof(GymGearsStartingArea)),
                [
                    new RegionConnection("Gym Gears - Granny's Island Portal", "{RETURNPORTAL}", ConnectionType.Warp),
                    new RegionConnection(GymGearsExpert1, "X1/J1"),
                    new RegionConnection(GymGearsExpert2, "X2/J1"),
                    new RegionConnection(GymGearsExpert2Boost, "X2+B1 | J1"),
                    new RegionConnection(GymGearsExpert3Boost, "X3+B1 | J1"),
                    new RegionConnection(GymGearsHiddenCoins),
                ]
            },
            {
                GetDescription(nameof(GymGearsExpert1)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(GymGearsExpert2)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(GymGearsExpert2Boost)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(GymGearsExpert3Boost)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(GymGearsHiddenCoins)),
                [
                    // Doesn't connect anywhere
                ]
            },

            #endregion

            #region Fecal Matters Connections

            {
                GetDescription(nameof(FecalMattersStartingArea)),
                [
                    new RegionConnection("Fecal Matters - Granny's Island Portal in Roundabout", "{RETURNPORTAL}", ConnectionType.Warp),
                    new RegionConnection(FecalMattersRoundaboutHillTier1, "J1/B1 | X1+NHPR"),
                    new RegionConnection(FecalMattersRoundaboutHillTier3, "J1/B2 | X2+B1"),
                    new RegionConnection(FecalMattersBoostOrJump, "J1/B1"),
                ]
            },
            {
                GetDescription(nameof(FecalMattersRoundaboutHillTier1)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(FecalMattersRoundaboutHillTier3)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(FecalMattersBoostOrJump)),
                [
                    new RegionConnection(FecalMattersBoost, "X1/B1"),
                ]
            },
            {
                GetDescription(nameof(FecalMattersBoost)),
                [
                    new RegionConnection(FecalMattersHighestGround, "X1/J1"),
                ]
            },
            {
                GetDescription(nameof(FecalMattersHighestGround)),
                [
                    // Doesn't connect anywhere
                ]
            },

            #endregion

            #region Flushed Away Connections

            {
                GetDescription(nameof(FlushedAwayStartingArea)),
                [
                    new RegionConnection(FlushedAwayPathSurroundingStartingArea, "X1/B1/J1"),
                    new RegionConnection(FlushedAwayPipeToUpperStartingArea, "X2+B2 | J1 | X3"),
                    new RegionConnection(FlushedAwayPipeAboveStartingArea, "X2+B1"),
                    new RegionConnection(FlushedAwayLedgeAboveStartingArea, "X2+B1"),
                    new RegionConnection(FlushedAwayCheckpointArea),
                ]
            },
            {
                GetDescription(nameof(FlushedAwayPathSurroundingStartingArea)),
                [
                    new RegionConnection(FlushedAwayPipeAboveStartingArea, "X1+B2+J1"),
                ]
            },
            {
                GetDescription(nameof(FlushedAwayPipeAboveStartingArea)),
                [
                    new RegionConnection(FlushedAwayStartingArea),
                    new RegionConnection(FlushedAwayPathSurroundingStartingArea),
                    new RegionConnection(FlushedAwayLedgeAboveStartingArea, "X1+B1 | J1"),
                ]
            },
            {
                GetDescription(nameof(FlushedAwayLedgeAboveStartingArea)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(FlushedAwayPipeToUpperStartingArea)),
                [
                    new RegionConnection("Flushed Away - Pipe in Entrance Sewage Stream", FlushedAwayPipeAboveStartingArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(FlushedAwayCheckpointArea)),
                [
                    new RegionConnection(FlushedAwayStartingArea, "X1 & B1/J1"),
                    new RegionConnection(FlushedAwayHighGroundAroundCheckpoint, "J1/B1"),
                    new RegionConnection(FlushedAwaySewageRamps, "B1/J1"),
                    new RegionConnection(FlushedAwayBelowSewageRamps),
                    new RegionConnection("Flushed Away - Pipe in Front of Checkpoint", FlushedAwayStartingArea, ConnectionType.Subwarp),
                    new RegionConnection(FlushedAwayCentralDrainArchway),
                    new RegionConnection(FlushedAwayCentralDrainWaterfallAccessible, "X1"),
                    new RegionConnection(FlushedAwayGearPillar, "X2/J1/B1"),
                    new RegionConnection("Flushed Away - Pipe Under Sewage Ramps", FlushedAwayAboveCentralDrain, ConnectionType.Subwarp),
                    new RegionConnection("Flushed Away - Pit After Skeletrone Dance Party", FlushedAwayCentralDrainArchway, ConnectionType.Subwarp),
                    new RegionConnection("Flushed Away - Tunnel After Gear Pillar", FlushedAwayCentralDrainArchway, ConnectionType.Subwarp),
                    new RegionConnection("Flushed Away - Pipe in Alligator Room", FlushedAwayCentralDrainArchway, ConnectionType.Subwarp),
                    new RegionConnection(FlushedAwayHiddenCoins),
                    new RegionConnection(FlushedAwayOutOfBounds, "X1+OOB+B1 & J1/X2"),
                ]
            },
            {
                GetDescription(nameof(FlushedAwayHighGroundAroundCheckpoint)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(FlushedAwaySewageRamps)),
                [
                    new RegionConnection(FlushedAwayAfterSewageRamps, "B1 | X3+J1"),
                ]
            },
            {
                GetDescription(nameof(FlushedAwayAfterSewageRamps)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(FlushedAwayBelowSewageRamps)),
                [
                    new RegionConnection(FlushedAwayPathFromRampsToCentralDrain),
                    new RegionConnection(FlushedAwayOutOfBounds, "X3+B1+J1"),
                ]
            },
            {
                GetDescription(nameof(FlushedAwayPathFromRampsToCentralDrain)),
                [
                    new RegionConnection(FlushedAwayBelowSewageRamps, "X1 & B1/J1"),
                    new RegionConnection(FlushedAwayCentralDrain),
                ]
            },
            {
                GetDescription(nameof(FlushedAwayGearPillar)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(FlushedAwayCentralDrain)),
                [
                    new RegionConnection(FlushedAwayCentralDrainHighGround, "B1/J1"),
                    new RegionConnection(FlushedAwayCentralDrainBunny, "X3+B1 | J1"),
                    new RegionConnection(FlushedAwayAboveCentralDrain, "B2"),
                    new RegionConnection("Flushed Away - Central Drain Exit Pipe", FlushedAwayCheckpointArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(FlushedAwayCentralDrainArchway)),
                [
                    new RegionConnection(FlushedAwayCentralDrain),
                    new RegionConnection(FlushedAwayCentralDrainArchwayAccessible, "X1"),
                    new RegionConnection(FlushedAwayCentralDrainBunny, "X3"),
                ]
            },
            {
                GetDescription(nameof(FlushedAwayCentralDrainArchwayAccessible)),
                [
                    new RegionConnection(FlushedAwayCentralDrainWaterfallAndArchwayAccessible)
                ]
            },
            {
                GetDescription(nameof(FlushedAwayCentralDrainWaterfallAccessible)),
                [
                    new RegionConnection(FlushedAwayCentralDrainWaterfallAndArchwayAccessible)
                ]
            },
            {
                GetDescription(nameof(FlushedAwayCentralDrainWaterfallAndArchwayAccessible)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(FlushedAwayCentralDrainBunny)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(FlushedAwayCentralDrainHighGround)),
                [
                    new RegionConnection(FlushedAwayCentralDrainArchwayAccessible),
                    new RegionConnection(FlushedAwayCentralDrainWaterfallAccessible),
                ]
            },
            {
                GetDescription(nameof(FlushedAwayAboveCentralDrain)),
                [
                    new RegionConnection(FlushedAwayCentralDrain),
                    new RegionConnection(FlushedAwayCentralDrainBunny, "X3"),
                ]
            },
            {
                GetDescription(nameof(FlushedAwayHiddenCoins)),
                [
                    // Doesn't connect anywhere
                ]
            },
            {
                GetDescription(nameof(FlushedAwayOutOfBounds)),
                [
                    // Doesn't connect anywhere
                ]
            },

            #endregion

            #region Maurizio's City Connections

            {
                GetDescription(nameof(MauriziosCityStartingArea)),
                [
                    new RegionConnection(MauriziosCitySpin, "SP"),
                    new RegionConnection(MauriziosCityLowerHighGround, "J1/B1"),
                    new RegionConnection(MauriziosCityTrickierHighGround, "J1 & X1/B1 | X1+B1 | J2"),
                    new RegionConnection(MauriziosCityRoofsUnderMaurizio, "J1"),
                    new RegionConnection(MauriziosCityIslandNearHatWorld, "J2 | X1/B2 & J1 | X1+B1"),
                    new RegionConnection(MauriziosCityExpert2, "X2/J1/B1"),
                    new RegionConnection(MauriziosCityExpert2RoofsUnderCheckpointBuilding, "X2/J1/B1"),
                    new RegionConnection(MauriziosCityCheckpointBuildingOnUpperLevel, "B1/J1"),
                    new RegionConnection(MauriziosCityOrangeBlocksOnRedBeams, "J2 | X1 & J1/B2 | X1+B1 & X2/OS"),
                    new RegionConnection("Maurizio's City - Painted Tunnel", PurpleTunnel, ConnectionType.Subwarp),
                    new RegionConnection("Maurizio's City - Hat World Entrance", MauriziosCityHatWorld, ConnectionType.Subwarp),
                    new RegionConnection("Maurizio's City - Mori-O-Tron on Upper Middle Level Between Cheese and Meat Shops", MauriziosCityCheckpointBuildingOnUpperLevel, ConnectionType.MoriOTron),
                    new RegionConnection("Maurizio's City - Mori-O-Tron on Upper Level Under Beams", MauriziosCityCheckpointBuildingOnUpperLevel, ConnectionType.MoriOTron),
                ]
            },
            {
                GetDescription(nameof(MauriziosCitySpin)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(MauriziosCityLowerHighGround)),
                [
                    new RegionConnection(MauriziosCityLowerPlazaCenterBuilding, "B1 | X1+J2"),
                ]
            },
            {
                GetDescription(nameof(MauriziosCityTrickierHighGround)),
                [
                    new RegionConnection(MauriziosCityFloatingOrangeBlockBunny, "NOS+B2+J2 | X1+B2 & X2/J1 | X3+B1"),
                    new RegionConnection(MauriziosCityFloatingOrangeBlockCloserCoins, "X2+J1"),
                    new RegionConnection(MauriziosCityFloatingOrangeBlockCoins, "X1/NOS/OS & B1 | X2+OS+J1"),
                    new RegionConnection(MauriziosCityMaurizioBuildingLower, "B1 | X1+J1"),
                ]
            },
            {
                GetDescription(nameof(MauriziosCityMaurizioBuildingLower)),
                [
                    new RegionConnection(MauriziosCityRoofsUnderMaurizio),
                    new RegionConnection(MauriziosCityMaurizioBuildingMiddle, "B1 | X3+J1"),
                ]
            },
            {
                GetDescription(nameof(MauriziosCityMaurizioBuildingMiddle)),
                [
                    new RegionConnection(MauriziosCityMaurizioBuildingUpper, "B2 & X1/J1 | X2+B1+J1 | X3+J1")
                ]
            },
            {
                GetDescription(nameof(MauriziosCityMaurizioBuildingUpper)),
                [
                    new RegionConnection(MauriziosCityFloatingOrangeBlockBunny, "X3+J1"),
                    new RegionConnection(MauriziosCityFloatingOrangeBlockCoins, "X2+J1")
                ]
            },
            {
                GetDescription(nameof(MauriziosCityIslandNearHatWorld)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(MauriziosCityExpert2)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(MauriziosCityExpert2RoofsUnderCheckpointBuilding)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(MauriziosCityCheckpointBuildingOnUpperLevel)),
                [
                    new RegionConnection(MauriziosCityStartingArea),
                    new RegionConnection(MauriziosCityExpert2RoofsUnderCheckpointBuilding),
                ]
            },
            {
                GetDescription(nameof(MauriziosCityLowerPlazaCenterBuilding)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(MauriziosCityFloatingOrangeBlockCloserCoins)),
                [
                    new RegionConnection(MauriziosCityFloatingOrangeBlockCoins, "OS")
                ]
            },
            {
                GetDescription(nameof(MauriziosCityFloatingOrangeBlockCoins)),
                [
                    new RegionConnection(MauriziosCityFloatingOrangeBlockCloserCoins),
                    new RegionConnection(MauriziosCityFloatingOrangeBlockBunny, "OS+J1+B2 | X1+OS+J1 & X2/B1"),
                    new RegionConnection(MauriziosCityLowerPlazaCenterBuilding, "OS & B1/J1"),
                ]
            },
            {
                GetDescription(nameof(MauriziosCityFloatingOrangeBlockBunny)),
                [
                    new RegionConnection(MauriziosCityLowerPlazaCenterBuilding)
                ]
            },
            {
                GetDescription(nameof(PurpleTunnel)),
                [
                    new RegionConnection("Purple Tunnel - Exit", MauriziosCityStartingArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(MauriziosCityHatWorld)),
                [
                    new RegionConnection("Maurizio's City Hat World - Exit", MauriziosCityStartingArea, ConnectionType.Subwarp),
                    new RegionConnection(AnyHatWorld),
                ]
            },

            #endregion

            #region Crash Test Industries Connections
            
            {
                GetDescription(nameof(CrashTestIndustriesStartingArea)),
                [
                    new RegionConnection("Crash Test Industries - Hat World Entrance", CrashTestIndustriesHatWorld, ConnectionType.Subwarp),
                    new RegionConnection(CrashTestIndustriesPipesAboveStartingArea, "PMB/PMJ"),
                    new RegionConnection(CrashTestIndustriesLedgeBelowStart, "X2/PMJ"),
                    new RegionConnection(CrashTestIndustriesHatWorldHat, "PMJ"),
                    new RegionConnection(CrashTestIndustriesPipesLeftOfFirstConveyor, "X1+NHPR | X2/PMJ"),
                    new RegionConnection(CrashTestIndustriesAfterFirstConveyorBelt, "SP/OS/PMJ | X1+PMB"),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesPipesAboveStartingArea)),
                [
                    new RegionConnection(CrashTestIndustriesLedgeBelowStart),
                    new RegionConnection(CrashTestIndustriesPipesLeftOfFirstConveyor),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesLedgeBelowStart)),
                [
                    new RegionConnection("Crash Test Industries - Mori-O-Tron on Ledge Below Starting Area", CrashTestIndustriesAfterFirstConveyorBelt, ConnectionType.MoriOTron),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesHatWorldHat)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesPipesLeftOfFirstConveyor)),
                [
                    new RegionConnection(CrashTestIndustriesLedgeBelowStart),
                    new RegionConnection(CrashTestIndustriesAfterFirstConveyorBelt),
                    new RegionConnection(CrashTestIndustriesLeftBeforeSecondConveyorBelt, "X1+PMB"),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesAfterFirstConveyorBelt)),
                [
                    new RegionConnection(CrashTestIndustriesStartingArea),
                    new RegionConnection(CrashTestIndustriesAfterSecondConveyorBelt, "X2/SP & X1/OS/PMB | PMJ"),
                    new RegionConnection(CrashTestIndustriesLeftBeforeSecondConveyorBelt, "X2/SP & OS | PMJ"),
                    new RegionConnection(CrashTestIndustriesPipesRightOfSecondConveyorBelt, "X2/SP & PMB"),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesLeftBeforeSecondConveyorBelt)),
                [
                    new RegionConnection(CrashTestIndustriesHighGroundLeftBeforeSecondConveyorBelt, "X1/OS & PMJ | PMB"),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesHighGroundLeftBeforeSecondConveyorBelt)),
                [
                    new RegionConnection(CrashTestIndustriesLedgeBelowStart),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesPipesRightOfSecondConveyorBelt)),
                [
                    new RegionConnection(CrashTestIndustriesWallPathwayRightOfSecondConveyorBelt),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesAfterSecondConveyorBelt)),
                [
                    new RegionConnection(CrashTestIndustriesAfterFirstConveyorBelt),
                    new RegionConnection(CrashTestIndustriesPlatformsAboveSecondCheckpointArea, "PMJ/PMB"),
                    new RegionConnection(CrashTestIndustriesAfterThirdConveyorBelt, "X2/SP & X1/PMB | PMJ"),
                    new RegionConnection(CrashTestIndustriesOrangeBridgeLeftOfThirdConveyorBelt, "OS & X2/PMJ/PMB"),
                    new RegionConnection(CrashTestIndustriesPipesRightOfSecondConveyorBelt, "X1 & PMB/PMJ"),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesPlatformsAboveSecondCheckpointArea)),
                [
                    new RegionConnection(CrashTestIndustriesHigherPlatformsAboveSecondCheckpointArea, "PMB | X3+PMJ"),
                    new RegionConnection(CrashTestIndustriesWallPathwayRightOfSecondConveyorBelt, "OS"),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesWallPathwayRightOfSecondConveyorBelt)),
                [
                    new RegionConnection(CrashTestIndustriesPathAboveSecondConveyorBelt, "PMB | X1+PMJ"),
                    new RegionConnection(CrashTestIndustriesHighDuctsRightOfStartingArea, "PMB | X3+PMJ")
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesPathAboveSecondConveyorBelt)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesHighDuctsRightOfStartingArea)),
                [
                    new RegionConnection(CrashTestIndustriesHatWorldHat),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesOrangeBridgeLeftOfThirdConveyorBelt)),
                [
                    new RegionConnection(CrashTestIndustriesAfterSecondConveyorBelt, "OS"),
                    new RegionConnection(CrashTestIndustriesAfterThirdConveyorBelt, "OS"),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesAfterThirdConveyorBelt)),
                [
                    new RegionConnection(CrashTestIndustriesAfterSecondConveyorBelt),
                    new RegionConnection(CrashTestIndustriesHighGroundLeftAfterThirdConveyorBelt, "PMB | X1+PMJ"),
                    new RegionConnection(CrashTestIndustriesSpiralPipeRightOfThirdConveyorBelt, "X1/PMJ"),
                    new RegionConnection(CrashTestIndustriesOrangeBridgeLeftOfThirdConveyorBelt, "OS"),
                    new RegionConnection(CrashTestIndustriesPlatformRightAfterThirdConveyorBelt, "OS"),
                    new RegionConnection(CrashTestIndustriesOrangeSwitchPlatform, "X2/SP & X1/PMB | PMJ"),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesHighGroundLeftAfterThirdConveyorBelt)),
                [
                    new RegionConnection(CrashTestIndustriesHigherGroundLeftAfterThirdConveyorBelt, "PMB | X3+PMJ"),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesHigherGroundLeftAfterThirdConveyorBelt)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesPlatformRightAfterThirdConveyorBelt)),
                [
                    new RegionConnection(CrashTestIndustriesSpiralPipeRightOfThirdConveyorBelt, "PMB"),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesSpiralPipeRightOfThirdConveyorBelt)),
                [
                    new RegionConnection(CrashTestIndustriesPlatformRightAfterThirdConveyorBelt),
                    new RegionConnection(CrashTestIndustriesThirdPlatformRightAfterThirdConveyorBelt, "PMB | X1+PMJ")
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesThirdPlatformRightAfterThirdConveyorBelt)),
                [
                    new RegionConnection(CrashTestIndustriesUppermostPlatformsRightAfterThirdConveyorBelt, "PMB | X3+PMJ"),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesUppermostPlatformsRightAfterThirdConveyorBelt)),
                [
                    new RegionConnection(CrashTestIndustriesHiddenCoinsAboveFinalConveyorBelt),
                    new RegionConnection(CrashTestIndustriesFinalArea, "X1+PMB+PMJ"),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesHiddenCoinsAboveFinalConveyorBelt)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesOrangeSwitchPlatform)),
                [
                    new RegionConnection(CrashTestIndustriesAfterThirdConveyorBelt),
                    new RegionConnection(CrashTestIndustriesFinalOrangeBridge, "OS"),
                    new RegionConnection(CrashTestIndustriesFinalArea, "X3+PMJ | X2+PMB"),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesFinalOrangeBridge)),
                [
                    new RegionConnection(CrashTestIndustriesOrangeSwitchPlatform, "OS"),
                    new RegionConnection(CrashTestIndustriesFinalArea, "OS"),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesFinalArea)),
                [
                    new RegionConnection(CrashTestIndustriesFinalOrangeBridge, "OS"),
                    new RegionConnection(PipeZoneStartingArea, "X3+PMJ"),
                    new RegionConnection("Crash Test Industries - Mori-O-Tron in Final Area", CrashTestIndustriesAfterThirdConveyorBelt, ConnectionType.MoriOTron),
                    new RegionConnection("Crash Test Industries - Pipe Zone Pipe", PipeZoneStartingArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(CrashTestIndustriesHatWorld)),
                [
                    new RegionConnection("Crash Test Industries Hat World - Exit", CrashTestIndustriesStartingArea, ConnectionType.Subwarp),
                    new RegionConnection(AnyHatWorld),
                ]
            },
            {
                GetDescription(nameof(PipeZoneStartingArea)),
                [
                    new RegionConnection("Pipe-Zone - Exit Pipe", CrashTestIndustriesFinalArea, ConnectionType.Subwarp),
                    new RegionConnection(PipeZoneFinalArea, "X1/SP"),
                ]
            },
            {
                GetDescription(nameof(PipeZoneFinalArea)),
                [
                    // No connections
                ]
            },

            #endregion

            #region Morio's Mind Connections

            {
                GetDescription(nameof(MoriosMindStartingArea)),
                [
                    new RegionConnection(MoriosMindStartingAreaLaserRange, "PassLaser"),
                ]
            },
            {
                GetDescription(nameof(MoriosMindStartingAreaLaserRange)),
                [
                    new RegionConnection(MoriosMindStartingArea),
                    new RegionConnection(MoriosMindHighGroundNearStart, "J2 | X1 & J1/B1"),
                    new RegionConnection(MoriosMindDreamingArea),
                    new RegionConnection(MoriosMindLeftPathHigherGround, "B1 | X1+J1"),
                    new RegionConnection(MoriosMindRightPathHighestGround, "B2 | X1+B1 & X2/J1 | X2+J2"),
                    new RegionConnection(MoriosMindTVs, "X1/PMJ/PMB"),
                ]
            },
            {
                GetDescription(nameof(MoriosMindLeftPathHigherGround)),
                [
                    new RegionConnection(MoriosMindLeftPathHighestGround, "B2 & X1/J1 | X1+B1 & X3/J1 & X2/NoLasers"),
                    new RegionConnection(MoriosMindLeftPath),
                ]
            },
            {
                GetDescription(nameof(MoriosMindLeftPathHighestGround)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(MoriosMindLeftPath)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(MoriosMindHighGroundNearStart)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(MoriosMindRightPathHighestGround)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(MoriosMindTVs)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(MoriosMindDreamingArea)),
                [
                    new RegionConnection(MoriosMindStartingAreaLaserRange, "X1+PassLaser | NoLasers"),
                    new RegionConnection(MoriosMindLeftPath, "X1+PassLaser | NoLasers"),
                    new RegionConnection("Morio's Mind - Dreaming Pipe", Dreaming, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(Dreaming)),
                [
                    new RegionConnection("Dreaming - Exit Pipe", MoriosMindDreamingArea, ConnectionType.Subwarp),
                ]
            },

            #endregion

            #region Ruined Observatory Connections

            {
                GetDescription(nameof(ObservingStartingArea)),
                [
                    new RegionConnection(ObservingEntranceArchway, "GP/B1/J1"),
                    new RegionConnection(ObservingLowWalls, "GP/B1/J1"),
                    new RegionConnection(ObservingWallSectionNearCliff, "GP"),
                ]
            },
            {
                GetDescription(nameof(ObservingEntranceArchway)),
                [
                    new RegionConnection(ObservingWallTowers, "X1+B1")
                ]
            },
            {
                GetDescription(nameof(ObservingLowWalls)),
                [
                    new RegionConnection(ObservingStartingArea, "SAR"),
                    new RegionConnection(ObservingInsideTheWalls),
                    new RegionConnection(ObservingWallSectionNearCliff, "J1"),
                    new RegionConnection(ObservingWallSectionNearOcean, "J1"),
                    new RegionConnection(ObservingAwkwardlyPositionedWalls, "J1"),
                    new RegionConnection(ObservingWallTowers, "J1 & X1/GP | J2"),
                ]
            },
            {
                GetDescription(nameof(ObservingWallSectionNearCliff)),
                [
                    new RegionConnection(ObservingInsideTheWalls),
                    new RegionConnection(ObservingStartingArea, "SAR"),
                ]
            },
            {
                GetDescription(nameof(ObservingWallSectionNearOcean)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(ObservingAwkwardlyPositionedWalls)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(ObservingWallTowers)),
                [
                    new RegionConnection(ObservingRooftopArea, "X1+B1")
                ]
            },
            {
                GetDescription(nameof(ObservingInsideTheWalls)),
                [
                    new RegionConnection(ObservingLowWalls, "GP/J1"),
                    new RegionConnection(ObservingWallSectionNearCliff, "GP"),
                    new RegionConnection(ObservingWallSectionNearOcean, "GP"),
                    new RegionConnection(ObservingAwkwardlyPositionedWalls, "GP"),
                    new RegionConnection(ObservingCliffOutcrop, "GP/B1/J1"),
                    new RegionConnection("Observing - Castle Entrance", TheGreenPlaceLowerFloors, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(ObservingCliffOutcrop)),
                [
                    new RegionConnection(ObservingFlatTowersAboveCliffArea, "J1 | B1+GP"),
                    new RegionConnection(ObservingTowerStructureAboveCliffArea, "J1 | B1+GP"),
                    new RegionConnection(ObservingTowerHat, "X2"),
                    new RegionConnection(ObservingWallSectionNearCliff),
                ]
            },
            {
                GetDescription(nameof(ObservingFlatTowersAboveCliffArea)),
                [
                    new RegionConnection(ObservingTowerHat)
                ]
            },
            {
                GetDescription(nameof(ObservingTowerStructureAboveCliffArea)),
                [
                    new RegionConnection(ObservingGreenPlaceExitPlatform, "GP/J1"),
                    new RegionConnection(ObservingCliffOutcrop),
                ]
            },
            {
                GetDescription(nameof(ObservingGreenPlaceExitPlatform)),
                [
                    new RegionConnection("Observing - Castle Exit", TheGreenPlaceUpperFloors, ConnectionType.Subwarp),
                    new RegionConnection(ObservingRooftopArea, "GP/J1"),
                    new RegionConnection(ObservingBrokenBridge, "GP | J1 & X1/B1"),
                    new RegionConnection(ObservingFlatTowersAboveCliffArea, "GP"),
                    new RegionConnection(ObservingTowerStructureAboveCliffArea),
                    new RegionConnection(ObservingWallSectionNearOcean),
                    new RegionConnection(ObservingTowersOnTheGreenPlaceExitPlatform, "X1 & J1/B1 | GP"),
                ]
            },
            {
                GetDescription(nameof(ObservingTowersOnTheGreenPlaceExitPlatform)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(ObservingBrokenBridge)),
                [
                    new RegionConnection(ObservingTelescopePlatform, "GP | J1 & X1/B1")
                ]
            },
            {
                GetDescription(nameof(ObservingTelescopePlatform)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(ObservingRooftopArea)),
                [
                    new RegionConnection("Observing - Rooftop Door", RooftopsStartingArea, ConnectionType.Subwarp, "GP/J1/B1"),
                    new RegionConnection(ObservingCastleRooftopLowerTowers, "B1 | X1+J2+GP"),
                    new RegionConnection(ObservingFlatTowersAboveCliffArea),
                    new RegionConnection(ObservingGreenPlaceExitPlatform),
                    new RegionConnection(ObservingStartingArea),
                ]
            },
            {
                GetDescription(nameof(ObservingCastleRooftopLowerTowers)),
                [
                    new RegionConnection(ObservingCastleRooftopUpperTowers, "B1"),
                ]
            },
            {
                GetDescription(nameof(ObservingCastleRooftopUpperTowers)),
                [
                    new RegionConnection(ObservingBrokenBridge, "B1"),
                    new RegionConnection(ObservingTelescopePlatform, "X1+X-2+B2 | X2+B1"),
                ]
            },
            {
                GetDescription(nameof(TheGreenPlaceLowerFloors)),
                [
                    new RegionConnection("The Green Place - Entrance Door", ObservingInsideTheWalls, ConnectionType.Subwarp),
                    new RegionConnection(TheGreenPlaceSecretLibrary, "MoskHat | X-2+X1+OOB+B2 | X2+OOB & X3/B1w"),
                    new RegionConnection(TheGreenPlaceMiddleFloors, "GP/J1"),
                    new RegionConnection(TheGreenPlaceGroundFloorLeftBookcase, "GP/J1 | X2+B2"),
                    new RegionConnection(TheGreenPlaceGroundFloorRightBookcases, "GP | X1+J1 | X-1+J2 | X1+X-2+B2 | X2+B1"),
                ]
            },
            {
                GetDescription(nameof(TheGreenPlaceGroundFloorLeftBookcase)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(TheGreenPlaceGroundFloorRightBookcases)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(TheGreenPlaceSecretLibrary)),
                [
                    new RegionConnection(TheGreenPlaceSecretLibraryFirstBookcase, "X1/J1 & GP | X-2+J2 | X2+J1"),
                ]
            },
            {
                GetDescription(nameof(TheGreenPlaceSecretLibraryFirstBookcase)),
                [
                    new RegionConnection(TheGreenPlaceSecretLibraryHighGround, "X2/J1"),
                ]
            },
            {
                GetDescription(nameof(TheGreenPlaceSecretLibraryHighGround)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(TheGreenPlaceMiddleFloors)),
                [
                    new RegionConnection(TheGreenPlaceLowerFloors, "GP/B1/J1"),
                    new RegionConnection(TheGreenPlaceMiddleFloorsHighGround, "GP/J1"),
                ]
            },
            {
                GetDescription(nameof(TheGreenPlaceMiddleFloorsHighGround)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(TheGreenPlaceUpperFloors)),
                [
                    new RegionConnection(TheGreenPlaceMiddleFloors),
                    new RegionConnection(TheGreenPlaceUpperFloorsHighGround, "GP/B1/J1"),
                    new RegionConnection("The Green Place - Exit Door", ObservingGreenPlaceExitPlatform, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(TheGreenPlaceUpperFloorsHighGround)),
                [
                    new RegionConnection(TheGreenPlaceMiddleFloorsHighGround, "X2+B1"),
                ]
            },
            {
                GetDescription(nameof(RooftopsStartingArea)),
                [
                    new RegionConnection("Rooftops - Exit", ObservingRooftopArea, ConnectionType.Subwarp, "SAR"),
                    new RegionConnection(RooftopsRoofInFrontOfStart, "GP/B1 | X1+J1"),
                    new RegionConnection(RooftopsFinalCollapsingBridgeArea, "B1"),
                ]
            },
            {
                GetDescription(nameof(RooftopsRoofInFrontOfStart)),
                [
                    new RegionConnection(RooftopsHighGround, "B2 | X1+B1 & GP/X2_J1")
                ]
            },
            {
                GetDescription(nameof(RooftopsHighGround)),
                [
                    // new RegionConnection(RooftopsFinalCollapsingBridgeArea), // Technically this is fully redundant, as you can boost behind the start trivially
                ]
            },
            {
                GetDescription(nameof(RooftopsFinalCollapsingBridgeArea)),
                [
                    // No connections
                ]
            },

            #endregion

            #region Tosla HQ Connections

            {
                GetDescription(nameof(AnticipationStartingArea)),
                [
                    new RegionConnection(AnticipationBunnyPillar, "B1+J1"),
                    new RegionConnection(AnticipationMoonCutsceneTrigger, "X2+B1+J1"),
                    new RegionConnection("Anticipation - Tosla HQ Front Door", ToslaHQStartingArea, ConnectionType.Subwarp, "Absurd")
                ]
            },
            {
                GetDescription(nameof(AnticipationBunnyPillar)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(AnticipationMoonCutsceneTrigger)),
                [
                    new RegionConnection("Anticipation - Rocket Cutscene", "{PORTAL}The Moon", ConnectionType.Warp, "RocketCutscene"),
                ]
            },
            {
                GetDescription(nameof(ToslaHQStartingArea)),
                [
                    new RegionConnection(ToslaHQBackCatwalkAboveStartingArea, "X-2+B2 | X1+B1 & X2/J1"),
                    new RegionConnection(ToslaHQLowerCatwalksInRoomLeftOfEntrance, "J1+Spike | X2+GP+Spike"),
                    new RegionConnection(ToslaHQHighGroundInRoomRightOfEntrance, "X2/J1 & Spike+GP | X-1+J2 | X1+J1"),
                ]
            },
            {
                GetDescription(nameof(ToslaHQBackCatwalkAboveStartingArea)),
                [
                    new RegionConnection(ToslaHQFrontCatwalksAboveStartingArea, "X-1+J2 | X1 & J1/B2"),
                ]
            },
            {
                GetDescription(nameof(ToslaHQFrontCatwalksAboveStartingArea)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(ToslaHQLowerCatwalksInRoomLeftOfEntrance)),
                [
                    new RegionConnection(ToslaHQUpperCatwalksInRoomLeftOfEntrance, "J1+Spike")
                ]
            },
            {
                GetDescription(nameof(ToslaHQUpperCatwalksInRoomLeftOfEntrance)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(ToslaHQHighGroundInRoomRightOfEntrance)),
                [
                    // No connections
                ]
            },

            #endregion

            #region The Moon Connections

            {
                GetDescription(nameof(MoonStartingArea)),
                [

                ]
            },

            #endregion

            #region Rocket Connections

            {
                GetDescription(nameof(RocketStartingArea)),
                [
                    new RegionConnection("Mosk's Rocket - Front Door", "{RETURNPORTAL}", ConnectionType.Warp),
                    new RegionConnection(RocketBombeachArcadePizzaArea, "J1/B1"),
                    new RegionConnection("Mosk's Rocket - Lab Memories Portal", LabMemoriesStartingArea, ConnectionType.Subwarp, "Bunny-Hub"),
                    new RegionConnection("Mosk's Rocket - Welcoming Climbs Portal", WelcomingClimbsStartingArea, ConnectionType.Subwarp, "Bunny-MH"),
                    new RegionConnection(RocketGymGearsArea, "X3+B1")
                ]
            },
            {
                GetDescription(nameof(RocketBombeachArcadePizzaArea)),
                [
                    new RegionConnection(RocketStartingArea),
                    new RegionConnection(RocketToslaOfficesArea, "J1 | X2+B2 | X3+B1"),
                    new RegionConnection("Mosk's Rocket - Bomb-it Portal", BombitStartingArea, ConnectionType.Subwarp, "Bunny-BB"),
                    new RegionConnection("Mosk's Rocket - Buttons Smashing Portal", ButtonsSmashingStartingArea, ConnectionType.Subwarp, "Bunny-AP"),
                    new RegionConnection("Mosk's Rocket - Pepperoni Portal", PepperoniStartingArea, ConnectionType.Subwarp, "Bunny-PT"),
                ]
            },
            {
                GetDescription(nameof(RocketToslaOfficesArea)),
                [
                    new RegionConnection(RocketBombeachArcadePizzaArea),
                    new RegionConnection(RocketGymGearsArea, "X1/B1 & J1"),
                    new RegionConnection("Mosk's Rocket - Stealthy Portal", StealthyStartingArea, ConnectionType.Subwarp, "Bunny-TO"),
                ]
            },
            {
                GetDescription(nameof(RocketGymGearsArea)),
                [
                    new RegionConnection(RocketBombeachArcadePizzaArea),
                    new RegionConnection(RocketFlushedArea, "B1/J2 | X1+J1"),
                    new RegionConnection("Mosk's Rocket - Podium Portal", PodiumStartingArea, ConnectionType.Subwarp, "Bunny-GG"),
                ]
            },
            {
                GetDescription(nameof(RocketFlushedArea)),
                [
                    new RegionConnection(RocketGymGearsArea),
                    new RegionConnection(RocketCityCrashMindArea, "B1 | X1+J2 | X2+J1"),
                    new RegionConnection(RocketFecalArea, "J1/B2 | X3+B1"),
                    new RegionConnection("Mosk's Rocket - Smelly Slimes Portal", SmellySlimesStartingArea, ConnectionType.Subwarp, "Bunny-FA"),
                ]
            },
            {
                GetDescription(nameof(RocketFecalArea)),
                [
                    new RegionConnection("Mosk's Rocket - Costipation Portal", CostipationStartingArea, ConnectionType.Subwarp, "Bunny-FM"),
                ]
            },
            {
                GetDescription(nameof(RocketCityCrashMindArea)),
                [
                    new RegionConnection(RocketFlushedArea),
                    new RegionConnection(RocketCoinsToFinalFloor, "J1 | X1+B2"),
                    new RegionConnection(RocketToslaHQArea, "J2 | X2+J1"),
                    new RegionConnection(RocketGoldenPropeller, "GP"),
                    new RegionConnection("Mosk's Rocket - Heroic Moves Portal", HeroicMovesStartingArea, ConnectionType.Subwarp, "J1/B1/GP & Bunny-MC"),
                    new RegionConnection("Mosk's Rocket - Conveyor Belts Portal", ConveyorBeltsStartingArea, ConnectionType.Subwarp, "Bunny-CTI"),
                    new RegionConnection("Mosk's Rocket - Eye Surgery Portal", EyeSurgeryStartingArea, ConnectionType.Subwarp, "Bunny-MM"),
                    new RegionConnection("Mosk's Rocket - Mid Air Portal", MidAirStartingArea, ConnectionType.Subwarp, "J1/B1/GP & Bunny-RO"),
                ]
            },
            {
                GetDescription(nameof(RocketGoldenPropeller)),
                [
                    new RegionConnection(RocketToslaHQArea),
                    new RegionConnection(LabMemoriesHighGround, $"X2+NSAR+J1 & {{{GetDescription(nameof(LabMemoriesStartingArea))}}}"),
                    new RegionConnection(WelcomingClimbsFirstGearArea, $"X2+NSAR & {{{GetDescription(nameof(WelcomingClimbsStartingArea))}}}"),
                    new RegionConnection(ButtonsSmashingHatPlatform, $"X2+NSAR & {{{GetDescription(nameof(ButtonsSmashingStartingArea))}}}"),
                    new RegionConnection(StealthyHalfwayUp, $"X1+NSAR & {{{GetDescription(nameof(StealthyStartingArea))}}}"),
                    new RegionConnection(PodiumFirstGearPillar, $"X1+NSAR & {{{GetDescription(nameof(PodiumStartingArea))}}}"),
                    new RegionConnection(CostipationHatArea, $"X2+NSAR & {{{GetDescription(nameof(CostipationStartingArea))}}}"),
                    new RegionConnection(CostipationRoadwayGearArea, $"X2+NSAR & {{{GetDescription(nameof(CostipationStartingArea))}}}"),
                    new RegionConnection(CostipationIslandGearArea, $"X2+NSAR & {{{GetDescription(nameof(CostipationStartingArea))}}}"),
                    new RegionConnection(HeroicMovesEnd, $"X1+NSAR & {{{GetDescription(nameof(HeroicMovesStartingArea))}}}"),
                    new RegionConnection(HeroicMovesBananaHatBeam, $"X1+NSAR & {{{GetDescription(nameof(HeroicMovesStartingArea))}}}"),
                    new RegionConnection(ConveyorBeltsPlatformAboveStartingArea, $"NSAR & {{{GetDescription(nameof(ConveyorBeltsStartingArea))}}}"),
                    new RegionConnection(ConveyorBeltsDuctsAboveStartingArea, $"NSAR & {{{GetDescription(nameof(ConveyorBeltsStartingArea))}}}"),
                    new RegionConnection(EyeSurgerySecondGear, $"X1+NSAR & {{{GetDescription(nameof(EyeSurgeryStartingArea))}}}"),
                    new RegionConnection(MidAirFirstTower, $"X1+NSAR & {{{GetDescription(nameof(MidAirStartingArea))}}}"),
                ]
            },
            {
                GetDescription(nameof(RocketCoinsToFinalFloor)),
                [
                    new RegionConnection(RocketCityCrashMindArea),
                ]
            },
            {
                GetDescription(nameof(RocketToslaHQArea)),
                [
                    new RegionConnection("Mosk's Rocket - Infiltration Portal", InfiltrationStartingArea, ConnectionType.Subwarp, "Bunny-HQ"),
                    new RegionConnection(RocketCoinsToFinalFloor),
                    new RegionConnection(RocketFinalFloorCheese, "B1/J2 | X1+J1"),
                ]
            },
            {
                GetDescription(nameof(RocketFinalFloorCheese)),
                [
                    new RegionConnection(RocketToslaHQArea),
                    new RegionConnection(RocketMoonArea, "B2"),
                ]
            },
            {
                GetDescription(nameof(RocketMoonArea)),
                [
                    new RegionConnection("Mosk's Rocket - Far Far Away Portal", FarFarAwayStartingArea, ConnectionType.Subwarp, "Bunny-TM"),
                    new RegionConnection(RocketFinalFloorCheese),
                ]
            },
            {
                GetDescription(nameof(LabMemoriesStartingArea)),
                [
                    new RegionConnection("Lab Memories - Mosk's Rocket Portal", RocketStartingArea, ConnectionType.Subwarp),
                    new RegionConnection(LabMemoriesFirstStep, "J1+Spike"),
                    new RegionConnection(LabMemoriesHighGround, "X3+J1"),
                ]
            },
            {
                GetDescription(nameof(LabMemoriesFirstStep)),
                [
                    new RegionConnection(LabMemoriesHighGround, "J2 | X2+J1"),
                ]
            },
            {
                GetDescription(nameof(LabMemoriesHighGround)),
                [
                    new RegionConnection(LabMemoriesFirstStep, "X3"),
                ]
            },
            {
                GetDescription(nameof(WelcomingClimbsStartingArea)),
                [
                    new RegionConnection("Welcoming Climbs - Mosk's Rocket Portal", RocketStartingArea, ConnectionType.Subwarp),
                    new RegionConnection(WelcomingClimbsFirstGearArea, "B2 & X1/J1 | X3+J1")
                ]
            },
            {
                GetDescription(nameof(WelcomingClimbsFirstGearArea)),
                [
                    new RegionConnection(WelcomingClimbsSecondGearArea, "B2 & X2/J1 | X3+J1+B1"),
                ]
            },
            {
                GetDescription(nameof(WelcomingClimbsSecondGearArea)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(BombitStartingArea)),
                [
                    new RegionConnection(BombitOuterArea, "J1/B1"),
                    new RegionConnection("Bomb-it - Mosk's Rocket Portal", RocketBombeachArcadePizzaArea, ConnectionType.Subwarp, "J1/B1"),
                ]
            },
            {
                GetDescription(nameof(BombitOuterArea)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(ButtonsSmashingStartingArea)),
                [
                    new RegionConnection(ButtonsSmashingButtons, "X1+B1 | B2"),
                    new RegionConnection("Buttons Smashing - Mosk's Rocket Portal", RocketBombeachArcadePizzaArea, ConnectionType.Subwarp),
                    new RegionConnection(ButtonsSmashingHatPlatform, "X2+J1")
                ]
            },
            {
                GetDescription(nameof(ButtonsSmashingButtons)),
                [
                    new RegionConnection(ButtonsSmashingHatPlatform, "X2+B1 | J1"),
                ]
            },
            {
                GetDescription(nameof(ButtonsSmashingHatPlatform)),
                [
                    new RegionConnection(ButtonsSmashingButtons)
                ]
            },
            {
                GetDescription(nameof(PepperoniStartingArea)),
                [
                    new RegionConnection(PepperoniPizzaOvens, "B1 & X1/J1 | X1+J1"),
                    new RegionConnection("Pepperoni - Mosk's Rocket Portal", RocketBombeachArcadePizzaArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(PepperoniPizzaOvens)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(StealthyStartingArea)),
                [
                    new RegionConnection(StealthyHalfwayUp, "B1 & X2/J1 | B2 | X3+J1"),
                    new RegionConnection("Stealthy - Mosk's Rocket Portal", RocketToslaOfficesArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(StealthyHalfwayUp)),
                [
                    new RegionConnection(StealthyTopArea, "J1"),
                ]
            },
            {
                GetDescription(nameof(StealthyTopArea)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(PodiumStartingArea)),
                [
                    new RegionConnection(PodiumFirstGearPillar, "X2+J1 | J2"),
                    new RegionConnection(PodiumHighGround, "X2+J1 | J2"),
                    new RegionConnection("Podium - Mosk's Rocket Portal", RocketGymGearsArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(PodiumFirstGearPillar)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(PodiumHighGround)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(CostipationStartingArea)),
                [
                    new RegionConnection("Costipation - Mosk's Rocket Portal", RocketFlushedArea, ConnectionType.Subwarp),
                    new RegionConnection(CostipationRoadwayGearArea, "B1 | X1+J1"),
                    new RegionConnection(CostipationIslandGearArea, "B2 | X1+B1 | X3+J1"),
                    new RegionConnection(CostipationHatArea, "B1 | X3+J1"),
                ]
            },
            {
                GetDescription(nameof(CostipationRoadwayGearArea)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(CostipationIslandGearArea)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(CostipationHatArea)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(SmellySlimesStartingArea)),
                [
                    new RegionConnection("Smelly Slimes - Entrance Mosk's Rocket Portal", RocketFlushedArea, ConnectionType.Subwarp),
                    new RegionConnection(SmellySlimesSidebars, "X2/J1/B1"),
                    new RegionConnection(SmellySlimesHatArea, "J1 | X2+B2 | X3+B1"),
                    new RegionConnection(SmellySlimesExit, "B1+J1 | X3 & B1/J1"),
                ]
            },
            {
                GetDescription(nameof(SmellySlimesSidebars)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(SmellySlimesExit)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(HeroicMovesStartingArea)),
                [
                    new RegionConnection("Heroic Moves - Mosk's Rocket Portal", RocketCityCrashMindArea, ConnectionType.Subwarp),
                    new RegionConnection(HeroicMovesEnd, "X3/J1/B1"),
                    new RegionConnection(HeroicMovesBananaHatBeam, "J1/B1"),
                ]
            },
            {
                GetDescription(nameof(HeroicMovesEnd)),
                [
                    new RegionConnection("Heroic Moves - Mori-O-Tron", HeroicMovesStartingArea, ConnectionType.MoriOTron)
                ]
            },
            {
                GetDescription(nameof(HeroicMovesBananaHatBeam)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(ConveyorBeltsStartingArea)),
                [
                    new RegionConnection("Conveyor Belts - Mosk's Rocket Portal Near Entrance", RocketCityCrashMindArea, ConnectionType.Subwarp),
                    new RegionConnection(ConveyorBeltsDuctsAboveStartingArea, "X1+B1 | NGPS+B1+J1 | X2+J1"),
                    new RegionConnection(ConveyorBeltsPlatformAboveStartingArea, "X1+B2+J1 | X2+J2"),
                    new RegionConnection(ConveyorBeltsLowerPath, "X2/B1 & J1"),
                    new RegionConnection(ConveyorBeltsUpperPath, "B2 & X1/J1 | X1+B1 & X3/J1"),
                ]
            },
            {
                GetDescription(nameof(ConveyorBeltsPlatformAboveStartingArea)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(ConveyorBeltsDuctsAboveStartingArea)),
                [
                    new RegionConnection(ConveyorBeltsLowerPath, "X2+B1"),
                ]
            },
            {
                GetDescription(nameof(ConveyorBeltsLowerPath)),
                [
                    new RegionConnection("Conveyor Belts - Mosk's Rocket Portal on Lower Path", RocketCityCrashMindArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(ConveyorBeltsUpperPath)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(EyeSurgeryStartingArea)),
                [
                    new RegionConnection("Eye Surgery - Mosk's Rocket Portal Near Start", RocketCityCrashMindArea, ConnectionType.Subwarp),
                    new RegionConnection(EyeSurgeryFirstGear, "X1/J1"),
                    new RegionConnection(EyeSurgerySecondGear, "X2/J1"),
                ]
            },
            {
                GetDescription(nameof(EyeSurgeryFirstGear)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(EyeSurgerySecondGear)),
                [
                    new RegionConnection("Eye Surgery - Mosk's Rocket Portal Near End", RocketCityCrashMindArea, ConnectionType.Subwarp),
                ]
            },
            {
                GetDescription(nameof(MidAirStartingArea)),
                [
                    new RegionConnection("Mid Air - Mosk's Rocket Portal Near Start", RocketCityCrashMindArea, ConnectionType.Subwarp),
                    new RegionConnection(MidAirFirstTower, "B1"),
                ]
            },
            {
                GetDescription(nameof(MidAirFirstTower)),
                [
                    new RegionConnection(MidAirUpperArea, "B2 & X1/J1/GP | X2+B1")
                ]
            },
            {
                GetDescription(nameof(MidAirUpperArea)),
                [
                    // No connections!
                ]
            },
            {
                GetDescription(nameof(InfiltrationStartingArea)),
                [
                    new RegionConnection("Infiltration - Mosk's Rocket Portal Near Start", RocketToslaHQArea, ConnectionType.Subwarp),
                    new RegionConnection(InfiltrationMiddleLayer, "X1/B1/J1"),
                    new RegionConnection(InfiltrationUpperLayer, "X1+J1"),
                ]
            },
            {
                GetDescription(nameof(InfiltrationMiddleLayer)),
                [
                    new RegionConnection(InfiltrationLowerLayer, "X1/B1"),
                    new RegionConnection(InfiltrationUpperLayer, "B1+J2"),
                ]
            },
            {
                GetDescription(nameof(InfiltrationLowerLayer)),
                [
                    new RegionConnection("Infiltration - Mosk's Rocket Portal on Lowest Level", RocketToslaHQArea, ConnectionType.Subwarp, "J1"),
                ]
            },
            {
                GetDescription(nameof(FarFarAwayStartingArea)),
                [
                    new RegionConnection("Far Far Away - Mosk's Rocket Portal Near Start", RocketMoonArea, ConnectionType.Subwarp),
                    new RegionConnection(FarFarAwayGearAreas, "X2/B1 & J1 | X1+J2"),
                ]
            },
            {
                GetDescription(nameof(FarFarAwayGearAreas)),
                [
                    new RegionConnection("Far Far Away - Mosk's Rocket Portal Between Gears", RocketMoonArea, ConnectionType.Subwarp),
                    new RegionConnection(FarFarAwayHatPillar, "J2 | X2+J1"),
                ]
            },
            {
                GetDescription(nameof(FarFarAwayHatPillar)),
                [
                    // No connections
                ]
            },

            #endregion

            #region Baby Steps! Connections

            {
                GetDescription(nameof(BabyStepsStartingArea)),
                [
                    new RegionConnection(BabyStepsMainArea, "X1/J1/B1")
                ]
            },
            {
                GetDescription(nameof(BabyStepsMainArea)),
                [
                    new RegionConnection(BabyStepsPillar, "B1/J2 | X1+J1")
                ]
            },
            {
                GetDescription(nameof(BabyStepsPillar)),
                [
                    // No connections
                ]
            },

            #endregion

            #region Getting Gud! Connections

            {
                GetDescription(nameof(GettingGudStartingArea)),
                [
                    new RegionConnection(GettingGudLowerSpikes, "J1/Spike | X2+B1"),
                    new RegionConnection(GettingGudMiddleFloor, "X1+J1 | B1+Spike | J2"),
                ]
            },
            {
                GetDescription(nameof(GettingGudLowerSpikes)),
                [
                    // No connections
                ]
            },
            {
                GetDescription(nameof(GettingGudMiddleFloor)),
                [
                    new RegionConnection(GettingGudHighGround, "B1 | X1+J2 | X3+J1"),
                    new RegionConnection(GettingGudInTheAir, "X1+B1"),
                ]
            },
            {
                GetDescription(nameof(GettingGudHighGround)),
                [
                    new RegionConnection(GettingGudInTheAir, "X1+J1 | J2/B2"),
                ]
            },

            #endregion

            #region Pro Tricks! Regions
            
            {
                GetDescription(nameof(ProTricksStartingArea)),
                [
                    new RegionConnection(ProTricksFirstGapRamp, "B1/J1"),
                    new RegionConnection(ProTricksFinalSection, "J2 | X2+J1"),
                ]
            },
            {
                GetDescription(nameof(ProTricksFirstGapRamp)),
                [
                    new RegionConnection(ProTricksMiddleSection, "B1 | X1+J1"),
                ]
            },
            {
                GetDescription(nameof(ProTricksMiddleSection)),
                [
                    new RegionConnection(ProTricksFinalSection, "X1/J1 & B1"),
                ]
            },
            {
                GetDescription(nameof(ProTricksFinalSection)),
                [
                    // No connections
                ]
            },

            #endregion
        };

        public static bool MultiCopy { get; set; }
        public static List<Tuple<string, string>> MultiCopyIDsTypes { get; set; }
        public static Dictionary<string, int> MultiCopyTypeCounts { get; set; }
        public static bool CheckLocation(string type, string id)
        {
            if (!Enabled)
                return false;
            var areas = KnownIDs.Where(area => area.Item2.ContainsKey(id)).ToList();
            switch (areas.Count)
            {
                case 1:
                    if (!string.IsNullOrEmpty(type))
                    {
                        var specialRuleText = string.Empty;
                        if (SpecialRules.ContainsKey(GameplayMaster.instance.levelId.ToString()))
                        {
                            if (SpecialRules[GameplayMaster.instance.levelId.ToString()]
                                .ContainsKey(areas[0].Item2[id]))
                            {
                                specialRuleText = $" [SPECIAL RULE: {SpecialRules[GameplayMaster.instance.levelId.ToString()][areas[0].Item2[id]]}]";
                            }
                        }
                        Plugin.Log($"[KNOWN] Picked up \"{areas[0].Item2[id]}\" from area \"{areas[0].Item1}\". ID: {id}{specialRuleText}");
                        if (ExtraClipboardInfo)
                            GUIUtility.systemCopyBuffer = areas[0].Item2[id];
                    }
                    return true;
                case > 1:
                    if (!string.IsNullOrEmpty(type))
                        Plugin.Log($"ERROR: ITEM WITH ID {id} IS FOUND IN MULTIPLE AREAS!");
                    break;
                default:
                    if (!string.IsNullOrEmpty(type))
                        Plugin.Log($"Picked up unknown item of type \"{type}\". ID: {id}");
                    break;
            }

            if (!string.IsNullOrEmpty(type))
            {
                if (!MultiCopy)
                {
                    GUIUtility.systemCopyBuffer = id;
                }
                else
                {
                    var convertedType = type;
                    switch (type)
                    {
                        case "gear":
                        case "Gear (BonusScript)":
                            convertedType = "Gear";
                            break;
                        case "bunny":
                        case "BonusBunny (BonusScript)":
                            convertedType = "Bunny";
                            break;
                        case "coin":
                            convertedType = "Coin";
                            break;
                        case "bigCoin10":
                            convertedType = "Coin Bag";
                            break;
                        case "bigCoin25":
                            convertedType = "Chest";
                            break;
                        case "bigCoin100":
                            convertedType = "Safe";
                            break;
                        case "cheese":
                            convertedType = "Cheese";
                            break;
                        case "checkpoint":
                            convertedType = "Checkpoint";
                            break;
                    }
                    MultiCopyIDsTypes.Add(new Tuple<string, string>(id, convertedType));
                    if (!MultiCopyTypeCounts.ContainsKey(convertedType))
                    {
                        MultiCopyTypeCounts[convertedType] = 0;
                    }

                    MultiCopyTypeCounts[convertedType]++;
                }
            }
            return false;
        }

        public static Tuple<string, string> GetKnownItemNameArea(string id)
        {
            var areas = KnownIDs.Where(area => area.Item2.ContainsKey(id)).ToList();
            return areas.Count >= 1 ? new Tuple<string, string>(areas[0].Item2[id], areas[0].Item1) : null;
        }

        public static string GetDescription(string fieldName)
        {
            string result;
            FieldInfo fi = typeof(DebugLocationHelper).GetField(fieldName);
            if (fi != null)
            {
                try
                {
                    object[] descriptionAttrs = fi.GetCustomAttributes(typeof(DescriptionAttribute), false);
                    DescriptionAttribute description = (DescriptionAttribute)descriptionAttrs[0];
                    result = (description.Description);
                }
                catch
                {
                    result = null;
                }
            }
            else
            {
                result = null;
            }

            return result;
        }

        public static void GenerateJson(string name)
        {
            if (DebugLocationHelper.Enabled)
            {
                Plugin.Log("Before bonuses", false);
                var bonuses = Object.FindObjectsByType<BonusScript>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(o =>
                    (o.myIdentity is BonusScript.Identity.gear or BonusScript.Identity.bunny && !o.gameObject.name.Equals("ModdedGear"))
                        || ((o.myIdentity is BonusScript.Identity.coin or BonusScript.Identity.bigCoin10 or BonusScript.Identity.bigCoin25
                        or BonusScript.Identity.bigCoin100) && o.coinIndex >= 0)).ToList();
                var unknownBonuses = bonuses.Where(o => !DebugLocationHelper.CheckLocation(string.Empty, APCollectableManager.GetIDString(o))).ToList();
                if (unknownBonuses != null && unknownBonuses.Count < 10)
                {
                    foreach (var bonus in unknownBonuses)
                    {
                        try
                        {
                            Plugin.Log(
                                $"Unknown {bonus.myIdentity} found at {bonus.transform.position}. \"{bonus.transform.parent?.gameObject.name ?? "<null>"}\" -> \"{bonus.gameObject.name}\" LocalPos: {bonus.transform.localPosition}");
                        }
                        catch(Exception e)
                        {
                            Plugin.BepinLogger.LogWarning(e);
                        }
                    }
                }
                var cheeses = Object.FindObjectsByType<CheeseScript>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
                var checkpoints = CheckpointScript.list;
                var hats = Object.FindObjectsByType<HatBuyScript>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                    .Count(o => !o.versioneArmadio);
                var checkIds = new List<string>();
                foreach (var checkpoint in checkpoints)
                {
                    var id = APCheckpointManager.GetCheckpointStringID(checkpoint);
                    if (checkIds.Contains(id))
                    {
                        Plugin.Log("ERROR: CHECKPOINT ID NOT UNIQUE. NEW HASHING MECHANISM NEEDED.");
                    }
                    //var check = DebugLocationHelper.KnownIDs.FirstOrDefault(area => area.Item2.ContainsKey(id));
                    //Plugin.Log(check == null
                    //    ? $"Found unknown checkpoint at {self.transform.position}"
                    //    : $"Found known checkpoint \"{check.Item2[id]}\"");
                    checkIds.Add(id);
                }

                //var activeBonuses = Object.FindObjectsOfType<BonusScript>(false).Count(o =>
                //    o.myIdentity is BonusScript.Identity.coin or BonusScript.Identity.gear or BonusScript.Identity.bunny
                //        or BonusScript.Identity.bigCoin10 or BonusScript.Identity.bigCoin25
                //        or BonusScript.Identity.bigCoin100);
                var documentedChecks = 0;
                Plugin.Log("Before per level check", false);
                if (DebugLocationHelper.PerLevelIDs.ContainsKey(GameplayMaster.instance.levelId.ToString()))
                {
                    Plugin.Log("After per level check", false);
                    documentedChecks = DebugLocationHelper.PerLevelIDs[GameplayMaster.instance.levelId.ToString()].Sum(known => known.Count(o => !string.IsNullOrEmpty(o.Key)));

                    Plugin.Log("Before JSON gen", false);
                    var json = "{";
                    //var i = 0;
                    foreach (var subregion in DebugLocationHelper.PerLevelIDs[
                                 GameplayMaster.instance.levelId.ToString()])
                    {
                        var regionName = DebugLocationHelper.KnownIDs.First(o => o.Item2.Equals(subregion)).Item1;
                        if (regionName.Contains("Special Rules"))
                        {
                            continue;
                        }

                        var sublevelname = regionName;
                        if (sublevelname.Contains(" - "))
                        {
                            sublevelname = sublevelname.Substring(0, sublevelname.IndexOf(" - ", StringComparison.Ordinal)).TrimEnd();
                        }
                        var regionItems = new List<KeyValuePair<string, string>>();
                        var regionCoins = new List<KeyValuePair<string, string>>();
                        var regionCoinbags = new List<KeyValuePair<string, string>>();
                        var regionChests = new List<KeyValuePair<string, string>>();
                        var regionSafes = new List<KeyValuePair<string, string>>();
                        var regionCheeses = new List<KeyValuePair<string, string>>();
                        var regionGears = new List<KeyValuePair<string, string>>();
                        var regionBunnies = new List<KeyValuePair<string, string>>();
                        var regionCheckpoints = new List<KeyValuePair<string, string>>();
                        var regionHats = new List<KeyValuePair<string, string>>();
                        var regionConnections = new List<DebugLocationHelper.RegionConnection>();
                        var regionWarps = new List<Tuple<DebugLocationHelper.RegionConnection, WarpInfo>> ();
                        var regionSubwarps = new List<Tuple<DebugLocationHelper.RegionConnection, WarpInfo>>();
                        var regionMoriOTrons = new List<DebugLocationHelper.RegionConnection>();
                        foreach (var c in subregion)
                        {
                            if (string.IsNullOrEmpty(c.Key))
                                continue; // Skip placeholders 
                            if (c.Value.StartsWith("Purchase "))
                            {
                                regionHats.Add(new(c.Key, c.Value.Substring("Purchase ".Length)));
                            }
                            else if (c.Value.Contains("- Bunny - "))
                            {
                                regionBunnies.Add(c);
                            }
                            else if (c.Value.Contains("- Gear - "))
                            {
                                regionGears.Add(c);
                            }
                            else if (c.Value.Contains("- Cheese"))
                            {
                                regionCheeses.Add(c);
                            }
                            else if (c.Value.Contains("- Chest"))
                            {
                                regionChests.Add(c);
                            }
                            else if (c.Value.Contains("- Safe"))
                            {
                                regionSafes.Add(c);
                            }
                            else if (c.Value.Contains("- Coin Bag"))
                            {
                                regionCoinbags.Add(c);
                            }
                            else if (c.Value.Contains("- Coin"))
                            {
                                regionCoins.Add(c);
                            }
                            else if (c.Value.Contains("Checkpoint"))
                            {
                                regionCheckpoints.Add(c);
                            }
                            else if (c.Value.EndsWith("- Gear"))
                            {
                                regionGears.Add(c);
                            }
                            else if (c.Value.EndsWith("- Bunny"))
                            {
                                regionBunnies.Add(c);
                            }
                            else if (c.Value.Contains("Checkpoint"))
                            {
                                regionCheckpoints.Add(c);
                            }
                            else
                            {
                                Plugin.Log($"WARNING: COULD NOT SORT \"{c.Value}\"");
                                regionItems.Add(c);
                            }
                        }

                        if (DebugLocationHelper.RegionConnections.ContainsKey(regionName))
                        {
                            foreach (var connection in DebugLocationHelper.RegionConnections[regionName])
                            {
                                var warpId =
                                    WarpInfo.KnownWarps.FirstOrDefault(o => o.Name.Equals(connection.Name));
                                switch (connection.ConnectingType)
                                {
                                    case DebugLocationHelper.ConnectionType.Connection:
                                        regionConnections.Add(connection);
                                        break;
                                    case DebugLocationHelper.ConnectionType.Subwarp:
                                        if (warpId == null)
                                            Plugin.Log($"WARNING: {connection.Name} not found in WarpIdentifiers!", true);
                                        regionSubwarps.Add(new(connection, warpId));
                                        break;
                                    case DebugLocationHelper.ConnectionType.Warp:
                                        if (warpId == null)
                                            Plugin.Log($"WARNING: {connection.Name} not found in WarpIdentifiers!", true);
                                        regionWarps.Add(new(connection, warpId));
                                        break;
                                    case DebugLocationHelper.ConnectionType.MoriOTron:
                                        regionMoriOTrons.Add(connection);
                                        break;
                                    default:
                                        throw new ArgumentOutOfRangeException($"Unknown Warp Type {connection.ConnectingType} for {connection.Name}");
                                }
                            }
                        }
                        else
                        {
                            Plugin.Log($"WARNING: NO CONNECTION DATA FOUND FOR \"{regionName}\"");
                        }

                        json += $"\n  \"{regionName}\": {{";
                        var level = GameplayMaster.instance.levelId == Data.LevelId.Hub
                            ? "Hub"
                            : Data.levelDataList[(int) GameplayMaster.instance.levelId].GetName();
                        if (level.Equals(sublevelname, StringComparison.OrdinalIgnoreCase))
                            level = sublevelname;
                        json += $"\n    \"level\": \"{level}\",";
                        json += $"\n    \"sublevel\": \"{sublevelname}\",";
                        if (GameplayMaster.instance.levelId == Data.LevelId.L16_Rocket)
                        {
                            json += $"\n    \"kaizolevel\": \"";
                            switch (sublevelname)
                            {
                                case "Lab Memories":
                                    json += "Hub";
                                    break;
                                case "Welcoming Climbs":
                                    json += Data.levelDataList[(int)Data.LevelId.L3_MoriosHome].GetName();
                                    break;
                                case "Bomb-it":
                                    json += Data.levelDataList[(int)Data.LevelId.L1_Bombeach].GetName();
                                    break;
                                case "Buttons Smashing":
                                    json += Data.levelDataList[(int)Data.LevelId.L4_ArcadePanik].GetName();
                                    break;
                                case "Pepperoni":
                                    json += Data.levelDataList[(int)Data.LevelId.L2_PizzaTime].GetName();
                                    break;
                                case "Stealthy":
                                    json += Data.levelDataList[(int)Data.LevelId.L5_ToslaOffices].GetName();
                                    break;
                                case "Podium":
                                    json += Data.levelDataList[(int)Data.LevelId.L6_Gym].GetName();
                                    break;
                                case "Costipation": // Typo present in-game
                                case "Constipation":
                                    json += Data.levelDataList[(int)Data.LevelId.L7_PoopWorld].GetName();
                                    break;
                                case "Smelly Slimes":
                                    json += Data.levelDataList[(int)Data.LevelId.L8_Sewers].GetName();
                                    break;
                                case "Heroic Moves":
                                    json += Data.levelDataList[(int)Data.LevelId.L9_City].GetName();
                                    break;
                                case "Conveyor Belts":
                                    json += Data.levelDataList[(int)Data.LevelId.L10_CrashTestIndustries].GetName();
                                    break;
                                case "Eye surgery":
                                case "Eye Surgery":
                                    json += Data.levelDataList[(int)Data.LevelId.L12_MoriosMind].GetName();
                                    break;
                                case "Mid air":
                                case "Mid Air":
                                    json += Data.levelDataList[(int)Data.LevelId.L13_StarmanCastle].GetName();
                                    break;
                                case "Infiltration":
                                    json += Data.levelDataList[(int)Data.LevelId.L14_ToslaHQ].GetName();
                                    break;
                                case "Far far away":
                                case "Far Far Away":
                                    json += Data.levelDataList[(int)Data.LevelId.L15_Moon].GetName();
                                    break;
                                case "Mosk's Rocket":
                                default:
                                    json += sublevelname;
                                    break;
                            }
                            json += "\",";
                        }
                        if (regionGears.Any())
                        {
                            json += "\n    \"gears\": {";
                            json = regionGears.Aggregate(json, (current, v) => current + $"\n      \"{v.Value}\": {ulong.Parse(v.Key.Replace("_", ""))},");
                            json = json.TrimEnd(',') + "\n    ";
                            regionItems.AddRange(regionGears);
                            json += "},";
                        }
                        if (regionBunnies.Any())
                        {
                            json += "\n    \"bunnies\": {";
                            json = regionBunnies.Aggregate(json, (current, v) => current + $"\n      \"{v.Value}\": {ulong.Parse(v.Key.Replace("_", ""))},");
                            json = json.TrimEnd(',') + "\n    ";
                            regionItems.AddRange(regionBunnies);
                            json += "},";
                        }
                        if (regionSafes.Any())
                        {
                            json += "\n    \"safes\": {";
                            json = regionSafes.Aggregate(json, (current, v) => current + $"\n      \"{v.Value}\": {ulong.Parse(v.Key.Replace("_", ""))},");
                            json = json.TrimEnd(',') + "\n    ";
                            regionItems.AddRange(regionSafes);
                            json += "},";
                        }
                        if (regionChests.Any())
                        {
                            json += "\n    \"chests\": {";
                            json = regionChests.Aggregate(json, (current, v) => current + $"\n      \"{v.Value}\": {ulong.Parse(v.Key.Replace("_", ""))},");
                            json = json.TrimEnd(',') + "\n    ";
                            regionItems.AddRange(regionChests);
                            json += "},";
                        }
                        if (regionCoinbags.Any())
                        {
                            json += "\n    \"coinbags\": {";
                            json = regionCoinbags.Aggregate(json, (current, v) => current + $"\n      \"{v.Value}\": {ulong.Parse(v.Key.Replace("_", ""))},");
                            json = json.TrimEnd(',') + "\n    ";
                            regionItems.AddRange(regionCoinbags);
                            json += "},";
                        }
                        if (regionCoins.Any())
                        {
                            json += "\n    \"coins\": {";
                            json = regionCoins.Aggregate(json, (current, v) => current + $"\n      \"{v.Value}\": {ulong.Parse(v.Key.Replace("_", ""))},");
                            json = json.TrimEnd(',') + "\n    ";
                            regionItems.AddRange(regionCoins);
                            json += "},";
                        }
                        if (regionCheckpoints.Any())
                        {
                            json += "\n    \"checkpoints\": {";
                            json = regionCheckpoints.Aggregate(json, (current, v) => current + $"\n      \"{v.Value}\": {ulong.Parse(v.Key.Replace("_", ""))},");
                            json = json.TrimEnd(',') + "\n    ";
                            regionItems.AddRange(regionCheckpoints);
                            json += "},";
                        }
                        if (regionCheeses.Any())
                        {
                            json += "\n    \"cheeses\": {";
                            json = regionCheeses.Aggregate(json, (current, v) => current + $"\n      \"{v.Value}\": {ulong.Parse(v.Key.Replace("_", ""))},");
                            json = json.TrimEnd(',') + "\n    ";
                            regionItems.AddRange(regionCheeses);
                            json += "},";
                        }
                        if (regionHats.Any())
                        {
                            json += "\n    \"hats\": {";
                            json = regionHats.Aggregate(json, (current, v) => current + $"\n      \"{v.Value}\": {ulong.Parse(v.Key.Replace("_", ""))},");
                            json = json.TrimEnd(',') + "\n    ";
                            regionItems.AddRange(regionHats);
                            json += "},";
                        }
                        if (regionConnections.Any())
                        {
                            json += "\n    \"connections\": {";
                            json = regionConnections.Aggregate(json, (current, v) => current + $"\n      \"{v.DestinationRegion}\": \"{v.Rules}\",");
                            json = json.TrimEnd(',') + "\n    ";
                            json += "},";
                        }
                        if (regionSubwarps.Any())
                        {
                            json += "\n    \"subwarps\": {";
                            json = regionSubwarps.Aggregate(json, (current, v) => current + $"\n      \"{v.Item1.Name}\": [\"{v.Item1.DestinationRegion}\", \"{v.Item1.Rules}\"],");
                            json = json.TrimEnd(',') + "\n    ";
                            json += "},";
                        }
                        if (regionWarps.Any())
                        {
                            json += "\n    \"warps\": {";
                            json = regionWarps.Aggregate(json, (current, v) => current + $"\n      \"{v.Item1.Name}\": [\"{v.Item1.DestinationRegion}\", \"{v.Item1.Rules}\"],");
                            json = json.TrimEnd(',') + "\n    ";
                            json += "},";
                        }
                        if (regionMoriOTrons.Any())
                        {
                            json += "\n    \"moriotrons\": {";
                            json = regionMoriOTrons.Aggregate(json, (current, v) => current + $"\n      \"{v.Name}\": \"{v.DestinationRegion}\",");
                            json = json.TrimEnd(',') + "\n    ";
                            json += "},";
                        }
                        if (DebugLocationHelper.SpecialRules.ContainsKey(GameplayMaster.instance.levelId.ToString()))
                        {
                            var specialRules = DebugLocationHelper.SpecialRules[GameplayMaster.instance.levelId.ToString()].Where(ruleItem =>
                                regionItems.Any(regionItem => regionItem.Value == ruleItem.Key)).ToArray();
                            if (specialRules.Any())
                            {
                                json += "\n    \"specialrules\": {";
                                json = specialRules.Aggregate(json, (current, v) => current + $"\n      \"{v.Key}\": \"{v.Value}\",");
                                json = json.TrimEnd(',') + "\n    ";
                                json += "}";
                            }
                        }
                        json = json.TrimEnd(',');
                        json += "\n  },";
                        foreach (var item in regionItems.Where(o => !o.Value.StartsWith($"{sublevelname} - ") && !regionHats.Contains(o)))
                        {
                            Plugin.Log($"WARNING: \"{item.Value}\" DOES NOT PROPERLY FOLLOW NAMING GUIDELINES");
                        }
                    }
                    json = json.TrimEnd(',');

                    json += "\n}";
                    GUIUtility.systemCopyBuffer = json;
                    Plugin.Log("JSON Generation successful");
                }
                else
                {
                    //GUIUtility.systemCopyBuffer = GameplayMaster.instance.levelId.ToString();
                }
                var fares = Object.FindObjectsByType<PersonParent>(FindObjectsInactive.Include, FindObjectsSortMode.None).Count(o => !o.justWantToTalk && o.myTarget != null && (o.dialogueDropDown == null || o.dialogueDropDown.GetComponent<DialogueScript>().gearIdToSpawn < 0));
                var s = $"{GameplayMaster.instance.levelId}: {name}. There are {bonuses.Count} AP collectables, {checkpoints.Count} checkpoints, {hats} purchasable hats, and {cheeses} remaining cheeses in all subareas here for a total of {bonuses.Count + cheeses + checkpoints.Count + hats} likely locations. Currently {documentedChecks} have been sorted into {(DebugLocationHelper.PerLevelIDs.ContainsKey(GameplayMaster.instance.levelId.ToString()) ? DebugLocationHelper.PerLevelIDs[GameplayMaster.instance.levelId.ToString()].Count : 0)} regions.";
                if (fares > 0)
                {
                    s += $" Additionally, {fares} non-gear fares are found here.";
                }
                Plugin.Log(s);
            }
        }
    }
}
#endif
