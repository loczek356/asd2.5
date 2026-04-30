
using System.Collections.Generic;
using System.Linq;
using ASD.Graphs;

/// <summary>
/// Klasa rozszerzająca klasę Graph o rozwiązania problemów największej kliki i izomorfizmu grafów metodą pełnego przeglądu (backtracking)
/// </summary>
public static class Lab10GraphExtender
{
    /// <summary>
    /// Wyznacza największą klikę w grafie i jej rozmiar metodą pełnego przeglądu (backtracking)
    /// </summary>
    /// <param name="g">Badany graf</param>
    /// <param name="clique">Wierzchołki znalezionej największej kliki - parametr wyjściowy</param>
    /// <returns>Rozmiar największej kliki</returns>
    /// <remarks>
    /// Nie wolno modyfikować badanego grafu.
    /// </remarks>
    public static int MaxClique(this Graph g, out int[] clique)
    {
        var c = new List<int>(); // Aktualnie budowana klika
        var mc = new List<int>(); // Największa możliwa klika
        FindClique(g, c, ref mc); // Chcemy zmieniać zmienną mc (chcemy tworzyć nową listę), więc przekazujemy ją przez ref
        clique = mc.ToArray();
        return mc.Count;
    }

    static void FindClique(Graph g, List<int> clique, ref List<int> maxClique)
    {
        // Próbujemy dodawać kolejne wierzchołki do aktualnej kliki. Zaczynamy od:
        // - 0, jeśli klika jest pusta,
        // - następnego po ostatnio dodanym, aby nie generować tych samych zbiorów wielokrotnie.
        //
        // Warunek końcowy pętli zawiera obcięcie:
        //   jeśli nawet po dodaniu wszystkich pozostałych wierzchołków nie da się uzyskać kliki
        //   większej od max_clique, to nie ma sensu dalej sprawdzać. To znaczy, jeśli
        //     v >= g.VertexCount - (maxClique.Count - clique.Count)  <=>  g.VertexCount - v <= maxClique.Count - clique.Count,
        //   to nawet po dodaniu wszystkich pozostałych wierzchołków nie uzyskamy kliki większej niż maxClique.Count.
        for (int v = clique.Count == 0 ? 0 : clique[clique.Count - 1] + 1; v < g.VertexCount - maxClique.Count + clique.Count; ++v)
        {
            // Dodatkowe obcięcie:
            //   wierzchołek o stopniu mniejszym niż rozmiar obecnie najlepszej kliki nie może należeć do większej kliki.
            if (g.OutNeighbors(v).Count() < maxClique.Count) continue;

            // Sprawdzamy, czy v jest połączony ze wszystkimi wierzchołkami znajdującymi się już w aktualnej klice.
            int i;
            for (i = 0; i < clique.Count; ++i)
                if (!g.HasEdge(clique[i], v))
                    break;

            if (i < clique.Count) continue;

            // v spełnia warunki, aby być dodanym do aktualnej kliki, więc dodajemy go i sprawdzamy, czy uda się znaleźć większą klikę.
            clique.Add(v);

            if (maxClique.Count < clique.Count)
                maxClique = new List<int>(clique);

            FindClique(g, clique, ref maxClique);

            clique.Remove(v);
        }
    }

    /// <summary>
    /// Bada izomorfizm grafów metodą pełnego przeglądu (backtracking)
    /// </summary>
    /// <param name="g">Pierwszy badany graf</param>
    /// <param name="h">Drugi badany graf</param>
    /// <param name="map">Mapowanie wierzchołków grafu h na wierzchołki grafu g (jeśli grafy nie są izomorficzne to null) - parametr wyjściowy</param>
    /// <returns>Informacja, czy grafy g i h są izomorficzne</returns>
    /// <remarks>
    /// 1) Uwzględniamy wagi krawędzi
    /// 3) Nie wolno modyfikować badanych grafów.
    /// </remarks>
    public static bool IsomorphismTest(this Graph<int> g, Graph<int> h, out int[] map)
    {
        // Domyślnie zakładamy brak mapowania
        map = null;

        // Jeśli grafy mają różną liczbę wierzchołków, to na pewno nie są izomorficzne
        if (g.VertexCount != h.VertexCount) return false;
        // Analogicznie dla krawędzi
        if (g.EdgeCount != h.EdgeCount) return false;

        // Możemy dodać inne szybkie (tzn. wielomianowe) sprawdzenia, które zaoszczędzą nam czas.
        // Na przykład, jeśli grafy mają różne rozkłady stopni wierzchołków, to na pewno nie są izomorficzne.
        // Możemy też sprawdzić rozkład wag krawędzi.

        // map[vh] = vg    <=>    wierzchołek vh z grafu h został odwzorowany na wierzchołek vg z grafu g
        map = new int[g.VertexCount];

        // Próbujemy przypisać kolejne wierzchołki z h do wierzchołków z g, zaczynając od pierwszego wierzchołka z h (vh = 0).
        // Musimy też pamiętać, które wierzchołki z g zostały już użyte, aby nie przypisać dwóch wierzchołków z h do tego samego wierzchołka z g.
        if (FindMapping(g, h, 0, new bool[g.VertexCount], map))
            return true;

        // Jeśli nie udało się znaleźć mapowania, zwracamy null
        map = null;
        return false;
    }

    static bool FindMapping(Graph<int> g, Graph<int> h, int vh, bool[] used, int[] map)
    {
        // Jeśli przypisaliśmy już wszystkie wierzchołki h, to znaleźliśmy izomorfizm.
        if (vh == h.VertexCount) return true;

        // IDEA:
        //   Na tym etapie wierzchołki [0...vh-1] z h zostały już przypisane do wierzchołków [map[0]...map[vh-1]] z g
        //   i próbujemy przypisać wierzchołek vh z h do jakiegoś wierzchołka vg z g.

        // Próbujemy przypisać bieżącemu wierzchołkowi vh z grafu h każdy wierzchołek vg z grafu g, ...
        for (int vg = 0; vg < g.VertexCount; ++vg)
        {
            // ... który nie został jeszcze użyty i który ma taki sam stopień jak vh. Jeśli stopnie są różne,
            // to na pewno nie mogą być odwzorowane na siebie, więc pomijamy takie przypadki.
            if (used[vg] || g.OutNeighbors(vg).Count() != h.OutNeighbors(vh).Count())
                continue;


            // Sprawdzamy zgodność z wcześniej ustalonymi odwzorowaniami:
            //   dla każdego wcześniejszego wierzchołka v z h weryfikujemy, czy istnienie krawędzi i jej waga zgadzają się po odwzorowaniu do g.
            int v;
            for (v = 0; v < vh; ++v)
                if (g.HasEdge(map[v], vg) != h.HasEdge(v, vh) || (h.HasEdge(v, vh) && g.GetEdgeWeight(map[v], vg) != h.GetEdgeWeight(v, vh)))
                    break;
            if (v < vh) continue; // Jeśli coś nie pasuje, to próbujemy inne odwzorowanie

            // vg jest zgodny z vh, więc przypisujemy je do siebie i przechodzimy do kolejnego wierzchołka z h.
            used[vg] = true;
            map[vh] = vg;
            if (FindMapping(g, h, vh + 1, used, map)) return true;
            used[vg] = false;
        }

        return false;
    }

}

