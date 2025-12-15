using System.Collections.Generic;
using System.Linq;
using RFIDCrypt.Database;

namespace FPCrypt
{
    public class Fingerprint
    {
        public string Name { get; set; }
        public string UID { get; set; }
        public int UserId { get; set; } = -1;

        public Fingerprint(string name, string uid, int userId = -1)
        {
            Name = name;
            UID = uid;
            UserId = userId;
        }

        public string getName() => Name;
        public string getFingerprintValue() => UID;
    }

    public class FingerprintManager
    {
        private static FingerprintManager instance;
        private List<Fingerprint> fingerprints = new List<Fingerprint>();
        private readonly SQLiteManager db;

        public int CurrentUserId { get; set; } = -1;

        private FingerprintManager()
        {
            db = new SQLiteManager("RFIDCrypt.db");
            LoadFromDatabase();
        }

        public static FingerprintManager getInstance()
        {
            if (instance == null)
                instance = new FingerprintManager();

            return instance;
        }

        public bool isPickable(string name)
        {
            return !fingerprints.Any(fp => fp.Name == name);
        }

        public bool existsUID(string uid)
        {
            return fingerprints.Any(fp => fp.UID == uid);
        }

        public bool isPresent(string uid)
        {
            return existsUID(uid);
        }

        public void addFP(Fingerprint fingerprint)
        {
            // agrega solo en memoria; la persistencia la llamamos aparte
            fingerprints.Add(fingerprint);
        }

        public void deleteByUID(string uid)
        {
            fingerprints.RemoveAll(fp => fp.UID == uid);
            db.UnassignRfid(uid, out var err);
        }

        public List<Fingerprint> getFingerprints()
        {
            return fingerprints;
        }

        public void modifyFP(Fingerprint oldFp, Fingerprint newFp)
        {
            deleteFP(oldFp);
            addFP(newFp);
        }

        public void deleteFP(Fingerprint fingerprint)
        {
            fingerprints.RemoveAll(fp => fp.UID == fingerprint.UID);
            // también eliminar en DB
            db.UnassignRfid(fingerprint.UID, out var err);
        }

        // ---------------------
        //  PERSISTENCIA
        // ---------------------
        public void LoadFromDatabase()
        {
            fingerprints.Clear();

            var rows = db.GetUserRfids(CurrentUserId);

            foreach (var (name, uid, userId) in rows)
            {
                fingerprints.Add(new Fingerprint(name, uid, userId));
            }
        }


        public bool SaveFingerprintToDatabase(Fingerprint fp, out string? error)
        {
            // delega a SQLiteManager para insertar
            return db.AssignRfidToUser(fp.UID, fp.UserId, fp.Name, out error);
        }
    }
}
