namespace htask4;

public class Country
{
    public string _name;
    private string _caapital;
    private int _population;
    private string _officialLanguage;

    public void SetCapital(string capital)
    {
        _caapital = capital;
    }

    public string GetCapital()
    {
        return "The capital is "+ _caapital;
    }

    public void SetPopulation(int population)
    {
        _population = population;
    }
    public int GetPopulation()
    {
        return _population;
    }

    public void SetOfficialLenguage(string officialLanguage)
    {
        _officialLanguage = officialLanguage;
    }

    public string GetOfficialLenguage()
    {
        return "The official language is "+ _officialLanguage;
    }

    public Country()
    {
        this._caapital = _caapital;
        this._name = _name;
        this._officialLanguage = _officialLanguage;
        this._population = _population;
    }
    public Country(string _name, int _population, string _caapital, string _officialLanguage)
    {
        this._caapital = _caapital;
        this._name = _name;
        this._officialLanguage = _officialLanguage;
        this._population = _population;
    }
}
