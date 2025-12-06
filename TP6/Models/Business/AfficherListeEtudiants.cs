using AfficherListeEtudiant.Models.Entities;

class AfficherListeEtudiants
{
    private List<Etudiant> liste;

    public AfficherListeEtudiants()
    {
        liste = new List<Etudiant>();
    }

    public void Charger()
    {
        liste = new List<Etudiant>()
        {
            new Etudiant("youssef","ben slimen",21),
            new Etudiant("nader","khiari",21),
            new Etudiant("rayen","haj hsin",21),
            new Etudiant("oussema","mallouli",40),
            new Etudiant("ahmed","najar",19)
        };
    }

    public void TrierParNom()
    {
        liste = liste.OrderBy(x => x.Nom).ToList();
    }

    public void TrierParAge()
    {
        liste = liste.OrderBy(x => x.Age).ToList();
    }

    public List<Etudiant> FilterParAge(int i, string signe)
    {
        switch (signe)
        {
            case ">": return liste.Where(x => x.Age > i).ToList();
            case "<": return liste.Where(x => x.Age < i).ToList();
            case "=": return liste.Where(x => x.Age == i).ToList();
            default: return liste;
        }
    }

    public List<Etudiant> GetListe() => liste;
}
