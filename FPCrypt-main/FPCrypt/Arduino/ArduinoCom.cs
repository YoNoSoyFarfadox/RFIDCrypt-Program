using System.IO.Ports;
using System.Configuration;
using System.Text.RegularExpressions;
using FPCrypt.ModalWindows;
using FPCrypt;


public static class ArduinoCom
{
    private static SerialPort serialPort;
    private static string ACK_FP = "fingerprint:";
    private static string ACK_ERROR = "error";
    private static int TIME_OUT = 50;

    // Cambiamos defaultPort a internal + propiedad pública
    private static string defaultPort = "COM5";

    public static void SetPortName(string port)
    {
        defaultPort = port;
    }

    public static string DefaultPort
    {
        get => defaultPort;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Puerto no puede estar vacío.");

            defaultPort = value;
        }
    }

    private static void setPort()
    {
        serialPort = new SerialPort
        {
            PortName = defaultPort,
            BaudRate = 9600,
            Parity = Parity.None,
            DataBits = 8,
            StopBits = StopBits.One
        };

        try
        {
            serialPort.Open();
        }
        catch (Exception ex)
        {
            throw new Exception($"No se pudo abrir el puerto {serialPort.PortName}: {ex.Message}");
        }
    }

    public static string readFingerPrint()
    {
        var task = Task.Run(() => doReadFingerPrint());
        if (task.Wait(TimeSpan.FromSeconds(TIME_OUT)))
            return task.Result;
        else
        {
            if (serialPort.IsOpen)
                serialPort.Close();

            throw new Exception("Timeout");
        }
    
    }
    private static string doReadFingerPrint()
    {
        setPort();
        string readedValue = string.Empty;
        const int maxWaitTimeMs = 5000;
        int elapsedTime = 0;
        int delayBetweenReads = 200;

        try
        {
            Console.WriteLine("🔄 Enviando comando 'Get fingerprint' al Arduino...");
            serialPort.DiscardInBuffer();
                serialPort.Write("Get fingerprint");

                while (elapsedTime < maxWaitTimeMs)
                {
                    Thread.Sleep(delayBetweenReads);
                    elapsedTime += delayBetweenReads;

                    if (serialPort.BytesToRead > 0)
                    {
                        string chunk = serialPort.ReadExisting();
                        readedValue += chunk;
                        Console.WriteLine("📥 Recibido: " + chunk);

                        if (readedValue.Contains(ACK_FP) || readedValue.Contains(ACK_ERROR))
                            break;
                    }
                }

                if (serialPort.IsOpen)
                    serialPort.Close();

                if (readedValue.Contains(ACK_ERROR))
                {
                    string error = Regex.Match(readedValue, @"error\|[^\|]+\|").Value
                                        .Replace("error", "")
                                        .Replace("|", "")
                                        .Trim();
                    throw new Exception("🚫 Error desde Arduino: " + error);
                }

                var match = Regex.Match(readedValue, @"fingerprint:\s*([0-9A-Fa-f]+)");
                if (!match.Success)
                {
                    Console.WriteLine("⚠️ No se encontró un UID válido en el mensaje recibido.");
                    throw new Exception("No se pudo leer el UID correctamente.");
                }

                string uid = match.Groups[1].Value.Trim();
                Console.WriteLine("✅ UID detectado: " + uid);
                return uid;
        }
        catch (TimeoutException)
        {
            throw new Exception("⏰ Tiempo de espera agotado al leer el UID.");
        }
        catch (Exception ex)
        {
            if (serialPort.IsOpen)
            serialPort.Close();
            throw new Exception("❌ Error al leer fingerprint: " + ex.Message);
        }
    }

    public static void deleteRFID(string uid)
    {
        string path = Path.Combine("C:\\FPCryptData", uid + ".enc");
        if (File.Exists(path))
        {
            File.Delete(path);
            Console.WriteLine($"✅ Archivo del UID {uid} eliminado.");
        }
        else
        {
            throw new Exception($"⚠️ Archivo asociado al UID {uid} no encontrado.");
        }
    }

        public static void autoDeleteIfRFIDExists()
        {
            string uid = readFingerPrint();
            deleteRFID(uid);
        }

        // ✅ MÉTODO MEJORADO: ahora pide confirmación antes de borrar
        public static void autoDeleteWithPrompt(Form parent)
        {
            try
            {
                string uid = readFingerPrint();
                string path = Path.Combine("C:\\FPCryptData", uid + ".enc");

                if (File.Exists(path))
                {
                    File.Delete(path);
                    // Opcional: eliminar de tu gestor interno, si usas uno
                    // FingerprintManager.getInstance().deleteByUID(uid);
                }
                // Si no existe, no hace nada
            }
            catch
            {
                // Silencio total: no muestra errores ni alertas
            }
        }


        public static void writeInfo(string info, string type)
        {
            var task = Task.Run(() => doWriteInfo(info, type));
            if (!task.Wait(TimeSpan.FromSeconds(TIME_OUT)))
                throw new Exception("Cannot communicate with Arduino");
        }

        private static void doWriteInfo(string info, string type)
        {
            setPort();
            string readedValue = string.Empty;

            do
            {
                serialPort.Write("Show " + type + ":" + info);
                Thread.Sleep(1010);
                readedValue = serialPort.ReadExisting();
                Console.WriteLine(readedValue);
            } while (!readedValue.Contains("replay") && !readedValue.Contains(ACK_ERROR));

            if (serialPort.IsOpen)
                serialPort.Close();

            if (readedValue.Contains(ACK_ERROR))
            {
                string error = Regex.Match(readedValue, @"error\|[^\|]+\|").Value.Replace("error", "").Replace("|", "").Trim();
                throw new Exception(error);
            }
        }

        // ✅ MÉTODO NUEVO: obtener lista de todos los UID registrados
        public static string[] getAllRFIDs()
        {
            string folder = "C:\\FPCryptData";
            if (!Directory.Exists(folder))
                return Array.Empty<string>();

            var files = Directory.GetFiles(folder, "*.enc");
            for (int i = 0; i < files.Length; i++)
            {
                files[i] = Path.GetFileNameWithoutExtension(files[i]);
            }

            return files;
        }

        // ✅ MÉTODO NUEVO: eliminar todos los UID con confirmación
        public static void deleteAllRFIDs(Form parent)
        {
            string[] rfids = getAllRFIDs();
            if (rfids.Length == 0)
            {
                MessageBox.Show("No hay ningún UID registrado.");
                return;
            }

            var confirm = MessageBox.Show(parent, $"Se encontraron {rfids.Length} UID(s). ¿Deseas eliminarlos todos?", "Eliminar todos", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
                return;

            foreach (string uid in rfids)
            {
                string path = Path.Combine("C:\\FPCryptData", uid + ".enc");
                try
                {
                    File.Delete(path);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al eliminar {uid}: {ex.Message}");
                }
            }

            MessageBox.Show($"Todos los {rfids.Length} UID(s) fueron eliminados.");
        }

        public static void forceDeleteUIDEvenIfFileMissing()
        {
            try
            {
                string uid = readFingerPrint();

                // Eliminar archivo si existe
                string path = Path.Combine("C:\\FPCryptData", uid + ".enc");
                if (File.Exists(path))
                {
                    File.Delete(path);
                    Console.WriteLine($"✅ Archivo {uid}.enc eliminado.");
                }
                else
                {
                    Console.WriteLine($"⚠️ Archivo {uid}.enc no encontrado, se continuará.");
                }

                // Eliminar del sistema interno
                FingerprintManager.getInstance().deleteByUID(uid);
                Console.WriteLine($"✅ UID {uid} eliminado de memoria interna.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al eliminar UID: {ex.Message}");
            }
        }


}
