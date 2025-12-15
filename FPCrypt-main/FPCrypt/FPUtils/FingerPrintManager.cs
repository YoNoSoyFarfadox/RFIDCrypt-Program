using System.Text.Json;

[Serializable]
public class FingerprintManager
{
    private IDictionary<string, Fingerprint> fingerprints;
    private HashSet<string> fingerprintNames;
    private int fingerprintCurrId;

    private static FingerprintManager? instance; // acepta null (CS8618 solucionado)
    private const string CLASS_FILE = "FingerPrintManager.class.json"; // ahora JSON

    public void deleteByUID(string uid)
    {
        if (!fingerprints.ContainsKey(uid))
            throw new NotSupportedException("Fingerprint not found");
        var fingerprint = fingerprints[uid];
        fingerprints.Remove(uid);
        fingerprintNames.Remove(fingerprint.getName());
        SaveToFile();
    }

    private FingerprintManager()
    {
        if (!File.Exists(CLASS_FILE) || new FileInfo(CLASS_FILE).Length == 0)
        {
            fingerprints = new Dictionary<string, Fingerprint>();
            fingerprintCurrId = 1;
            fingerprintNames = new HashSet<string>();
        }
        else
        {
            try
            {
                string json = File.ReadAllText(CLASS_FILE);
                var saved = JsonSerializer.Deserialize<FingerprintManager>(json);

                if (saved != null)
                {
                    fingerprints = saved.getMap();
                    fingerprintCurrId = saved.getCurrentId();
                    fingerprintNames = saved.getNames();
                }
                else
                {
                    fingerprints = new Dictionary<string, Fingerprint>();
                    fingerprintCurrId = 1;
                    fingerprintNames = new HashSet<string>();
                }
            }
            catch
            {
                fingerprints = new Dictionary<string, Fingerprint>();
                fingerprintCurrId = 1;
                fingerprintNames = new HashSet<string>();
            }
        }
    }

    public static FingerprintManager getInstance()
    {
        if (instance == null)
            instance = new FingerprintManager();

        return instance;
    }

    // 🔹 Método para guardar el estado actual en JSON
    private void SaveToFile()
    {
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(CLASS_FILE, json);
    }

    public void addFP(Fingerprint fingerprint)
    {
        if (fingerprints.ContainsKey(fingerprint.getFingerprintValue()))
            throw new NotSupportedException("Fingerprint already exists");

        fingerprints.Add(fingerprint.getFingerprintValue(), fingerprint);
        fingerprintNames.Add(fingerprint.getName());
        fingerprintCurrId++;
        SaveToFile();
    }

    public void deleteFP(Fingerprint fingerprint)
    {
        if (!fingerprints.Remove(fingerprint.getFingerprintValue()))
            throw new NotSupportedException("Fingerprint not found");

        fingerprintNames.Remove(fingerprint.getName());
        SaveToFile();
    }

    public void modifyFP(Fingerprint oldFingerprint, Fingerprint newFingerprint)
    {
        if (!fingerprints.ContainsKey(oldFingerprint.getFingerprintValue()))
            throw new NotSupportedException("Old fingerprint not found");

        fingerprints.Remove(oldFingerprint.getFingerprintValue());
        fingerprints.Add(newFingerprint.getFingerprintValue(), newFingerprint);
        fingerprintNames.Remove(oldFingerprint.getName());
        fingerprintNames.Add(newFingerprint.getName());
        SaveToFile();
    }

    protected IDictionary<string, Fingerprint> getMap() => fingerprints;
    protected HashSet<string> getNames() => fingerprintNames;
    public int getCurrentId() => fingerprintCurrId;
    public bool isPresent(string fingerprintValue) => fingerprints.ContainsKey(fingerprintValue);
    public List<Fingerprint> getFingerprints() => fingerprints.Values.ToList();

    public bool isPickable(string name)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentNullException(nameof(name));

        return !fingerprintNames.Contains(name);
    }
}
