using System;
using System.Collections.Generic;

namespace SalonSamochodowy.Models
{
    // Wartości = IdModelu w tabeli model
    public enum ModelBazowy
    {
        W124Sedan = 1,
        W124Coupe = 2,
        S124Kombi = 3
    }

    public enum RodzajSilnika
    {
        Nieznany = 0,
        Diesel20 = 1,
        Diesel25 = 2
    }

    public static class Cennik
    {
        // >>> TU USTAWIASZ CENY BAZOWE MODELI <<<
        private static readonly Dictionary<ModelBazowy, decimal> CenyModeli = new()
        {
            [ModelBazowy.W124Sedan] = 45_000m,
            [ModelBazowy.W124Coupe] = 60_000m,
            [ModelBazowy.S124Kombi] = 55_000m
        };

        // >>> TU USTAWIASZ DOPŁATY ZA SILNIKI <<<
        private static readonly Dictionary<RodzajSilnika, decimal> CenySilnikow = new()
        {
            [RodzajSilnika.Nieznany] = 0m,
            [RodzajSilnika.Diesel20] = 0m,      // wersja podstawowa
            [RodzajSilnika.Diesel25] = 8_000m   // dopłata za 2.5
        };

        public static decimal CenaModelu(int idModelu) =>
            Enum.IsDefined(typeof(ModelBazowy), idModelu)
                ? CenyModeli[(ModelBazowy)idModelu]
                : 0m;

        public static RodzajSilnika RozpoznajSilnik(string? paliwo, decimal pojemnosc)
        {
            var p = (paliwo ?? "").Trim().ToLowerInvariant();
            var poj = Math.Round(pojemnosc, 1);

            return (p, poj) switch
            {
                ("diesel", 2.0m) => RodzajSilnika.Diesel20,
                ("diesel", 2.5m) => RodzajSilnika.Diesel25,
                _ => RodzajSilnika.Nieznany
            };
        }

        public static decimal CenaSilnika(string? paliwo, decimal pojemnosc) =>
            CenySilnikow[RozpoznajSilnik(paliwo, pojemnosc)];
    }
}
