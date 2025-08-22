using CmisTest.Logic.Data;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace CmisTest.Logic.Tools.Implementations.Tests;

public partial class CrosswordSolverTests
{
    CrosswordData _data = new CrosswordData
    {
        Columns = 6,
        Rows = 6,
        CrosswordMatrix = new string[][]
        {
            new string[] { "M","R","A","K","Y","K" },
            new string[] { "Z","V","I","R","E","A" },
            new string[] { "S", "K", "O", "L", "A", "P" },
            new string[] { "P", "R", "A", "C", "E", "Y" },
            new string[] { "V", "L", "N", "A", "B", "A" },
            new string[] { "L", "I", "S", "T", "R", "A" },
        },
        Words = new List<string>
        {
            "MRAKY",
            "ZVIRE",
            "SKOLA",
            "PRACE",
            "VLNA",
            "LIST"
        }
    };

    CrosswordData _data2 = new CrosswordData
    {
        Columns = 13,
        Rows = 12,
        CrosswordMatrix =
        [
            "P,E,N,Z,I,O,N,A,R,A,V,A,P,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "O,A,O,I,S,E,K,E,R,A,E,S,A,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "L,K,S,N,T,I,M,A,N,Y,D,T,N,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "K,O,Í,T,R,A,K,T,O,R,O,A,O,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "O,L,T,E,I,O,M,A,A,S,U,Ř,R,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "P,O,K,R,E,S,S,L,L,L,C,Í,A,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "A,T,A,L,O,P,A,T,A,H,Í,K,M,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "N,O,T,O,M,A,N,U,R,D,O,Ř,A,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "Á,Č,P,K,O,S,T,K,A,A,U,T,E,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "K,F,L,A,S,T,R,A,K,A,V,O,Y,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "H,K,O,T,V,A,O,N,V,E,H,A,L,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "CH,A,R,A,R,A,B,O,V,É,P,E,S,".Split(',', StringSplitOptions.RemoveEmptyEntries)
        ],
        Words = [
            "ARABOVÉ",
            "DALMATIN",
            "DYNAMIT",
            "FLASTR",
            "KALHOTY",
            "KOLOTOČ",
            "KOPANÁ",
            "KOSTKA",
            "KOTVA",
            "LAHEV",
            "LOPATA",
            "LOUDAL",
            "NOSÍTKA",
            "OKRES",
            "OPAVA",
            "OSTRAVA",
            "OTOMAN",
            "PANÁK",
            "PANORAMA",
            "PASTI",
            "PENZION",
            "POKLOP",
            "RADAR",
            "RARACH",
            "SEKERA",
            "STAŘÍK",
            "STRAKA",
            "TALÍŘ",
            "TRAKTOR",
            "TUKAN",
            "VARAN",
            "VEDOUCÍ"
        ]
    };
    CrosswordData _data3 = new CrosswordData()
    {
        Columns = 16,
        Rows = 15,
        CrosswordMatrix = [
            "M,P,A,A,P,R,O,M,O,V,E,Ř,D,O,L,K,".Split(',',StringSplitOptions.RemoveEmptyEntries),
            "A,A,Ů,K,R,Á,Ř,M,E,T,E,L,I,C,E,A,".Split(',',StringSplitOptions.RemoveEmptyEntries),
            "L,K,K,L,N,D,Ž,S,M,Ě,L,Ý,M,U,Ž,L,".Split(',',StringSplitOptions.RemoveEmptyEntries),
            "Á,I,I,E,N,I,E,L,O,O,T,K,E,S,N,I,".Split(',',StringSplitOptions.RemoveEmptyEntries),
            "R,T,P,M,P,O,J,I,N,Ý,CH,A,D,L,A,B,".Split(',',StringSplitOptions.RemoveEmptyEntries),
            "Y,E,Á,A,I,U,C,A,R,A,K,Y,T,O,M,R,".Split(',',StringSplitOptions.RemoveEmptyEntries),
            "B,N,B,R,N,M,O,D,R,T,B,T,N,K,Z,A,".Split(',',StringSplitOptions.RemoveEmptyEntries),
            "A,O,Č,A,H,O,K,L,CH,K,R,Ů,Á,Ě,A,C,".Split(',',StringSplitOptions.RemoveEmptyEntries),
            "A,F,E,K,R,A,R,A,CH,O,A,R,M,Z,N,E,".Split(',',StringSplitOptions.RemoveEmptyEntries),
            "A,K,S,A,M,B,T,Á,J,S,T,S,Ý,T,J,N,".Split(',',StringSplitOptions.RemoveEmptyEntries),
            "K,A,T,E,Á,R,O,Z,M,Ě,R,L,V,M,A,U,".Split(',',StringSplitOptions.RemoveEmptyEntries),
            "S,A,N,A,N,A,U,R,V,A,A,H,A,T,B,O,".Split(',',StringSplitOptions.RemoveEmptyEntries),
            "O,Í,O,O,R,B,T,V,A,N,Á,N,L,L,M,L,".Split(',',StringSplitOptions.RemoveEmptyEntries),
            "I,N,S,P,E,K,C,E,A,A,K,J,E,L,O,A,".Split(',',StringSplitOptions.RemoveEmptyEntries),
            "K,T,T,C,A,L,Z,B,I,O,CH,E,M,I,K,K".Split(',',StringSplitOptions.RemoveEmptyEntries)
            ],
        Words = [
            "ANALÝZA",
            "ANANAS",
            "BALDACHÝN",
            "BIOCHEMIK",
            "BRATR",
            "ČESTNOST",
            "DŘEVOMOR",
            "FONETIKA",
            "CHATRNOST",
            "CHLOUPEK",
            "INSEKT",
            "INSPEKCE",
            "KALIBRACE",
            "KALOUN",
            "KAMENÍ",
            "KARAMELKA",
            "KIOSK",
            "KOMBAJN",
            "KRAJINKA",
            "LALOK",
            "LEONA",
            "MALÁ",
            "RYBA",
            "MANKO",
            "MANŽEL",
            "MASKA",
            "METELICE",
            "MIMIKA",
            "MOCHYNĚ",
            "MOTYKA",
            "MÝVAL",
            "OBTAH",
            "OLEIN",
            "OLEJKA",
            "PANORÁMA",
            "PIŽMO",
            "PŮLNOC",
            "RÁDIO",
            "REBARBORA",
            "SMĚLÝ",
            "MUŽ",
            "SMRTKA",
            "TRIEDR",
            "TROJZUBEC",
            "VĚTRÁK",
            "VZTAH",
            "ZKRATKA",
            "JINÝ",
            "ROZMĚR"
        ]
    };

    CrosswordData _data4 = new CrosswordData()
    { 
        Columns = 10,
        Rows = 11,
        CrosswordMatrix = [
            "K,A,L,T,J,S,H,O,D,A,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "L,L,P,U,K,L,T,O,A,T,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "A,K,T,A,A,K,A,A,R,R,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "S,A,A,N,L,A,K,P,E,A,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "A,R,P,O,V,P,T,O,K,K,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "R,H,O,M,O,L,I,C,E,A,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "K,O,L,S,P,E,K,E,S,R,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "O,R,A,O,C,A,A,L,T,P,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "S,P,O,K,V,S,T,I,A,A,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "M,A,T,K,A,F,T,K,A,T,".Split(',', StringSplitOptions.RemoveEmptyEntries),
            "A,I,A,K,O,S,T,K,A,Y".Split(',', StringSplitOptions.RemoveEmptyEntries)
            ],
        Words = [
            "ALKA", 
            "HORA", 
            "JUTA",
            "KAPLE", 
            "KARPATY",
            "KARTA", 
            "KASA", 
            "KAVKA",
            "KLAS", 
            "KOSMONAUT",
            "KOST", 
            "KROK", 
            "LAPKA",
            "MATKA", 
            "OKRASA", 
            "OPAT",
            "OSMA", 
            "PAKT", 
            "PATKA",
            "PIETA", 
            "POCEL", 
            "POVLAK",
            "PROHRA", 
            "SEKERA",
            "SHODA", 
            "SOPKA", 
            "TAKT",
            "TAKTIKA", 
            "TLAK", 
            "VOLHA"
            ]
    };
}
