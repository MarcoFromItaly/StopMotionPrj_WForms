using demo_winforms_csharp.Properties;
using Newtonsoft.Json;
using Nikon;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Windows.Forms;
using Xabe.FFmpeg;
class Methods
{
    public void TestAllCapabilities(NikonDevice device)
    {
        StringBuilder report = new StringBuilder();
        report.AppendLine("=== NIKON DEVICE CAPABILITIES REPORT ===");
        report.AppendLine($"Device: {device.Name}");
        report.AppendLine($"Date/Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        report.AppendLine(new string('=', 80));
        report.AppendLine();

        try
        {
            // Lista di capabilities conosciute da testare
            eNkMAIDCapability[] capabilitiesToTest = new eNkMAIDCapability[]
            {
            eNkMAIDCapability.kNkMAIDCapability_Capture,
            eNkMAIDCapability.kNkMAIDCapability_ExposureMode,
            eNkMAIDCapability.kNkMAIDCapability_Sensitivity,
            eNkMAIDCapability.kNkMAIDCapability_BatteryLevel,
            eNkMAIDCapability.kNkMAIDCapability_LiveViewStatus,
            eNkMAIDCapability.kNkMAIDCapability_FlashMode,
            eNkMAIDCapability.kNkMAIDCapability_FocalLength,
            eNkMAIDCapability.kNkMAIDCapability_DateTime,
            eNkMAIDCapability.kNkMAIDCapability_IsoControl,
            eNkMAIDCapability.kNkMAIDCapability_AutoFocus
            };

            report.AppendLine($"Testing {capabilitiesToTest.Length} known capabilities...\n");
            report.AppendLine(new string('-', 80));

            int testedCount = 0;
            int supportedCount = 0;

            foreach (var capID in capabilitiesToTest)
            {
                testedCount++;

                try
                {
                    // Controlla se la capability è supportata
                    if (!device.SupportsCapability(capID))
                    {
                        report.AppendLine($"\n[{testedCount}] {capID}");
                        report.AppendLine($"    [NOT SUPPORTED]");
                        continue;
                    }

                    supportedCount++;
                    report.AppendLine($"\n[{testedCount}] {capID}");

                    // Prova a leggere il valore - wrappato in try-catch
                    bool valueRead = false;

                    // Prova Enum
                    try
                    {
                        var enumData = device.GetEnum(capID);
                        if (enumData != null && enumData.Length >= 0)
                        {
                            report.AppendLine($"    [ENUM] Length: {enumData.Length}, Index: {enumData.Index}");
                            if (enumData.Length > 0)
                            {
                                report.AppendLine($"            Current Value: {enumData.Value}");
                                report.AppendLine($"            Available Values (first 10):");
                                for (int i = 0; i < Math.Min(enumData.Length, 10); i++)
                                {
                                    report.AppendLine($"              [{i}] {enumData[i]}");
                                }
                                if (enumData.Length > 10)
                                    report.AppendLine($"              ... and {enumData.Length - 10} more");
                            }
                            valueRead = true;
                        }
                    }
                    catch { }

                    // Prova Unsigned
                    if (!valueRead)
                    {
                        try
                        {
                            uint value = device.GetUnsigned(capID);
                            report.AppendLine($"    [UNSIGNED] Value: {value}");
                            valueRead = true;
                        }
                        catch { }
                    }

                    // Prova Integer
                    if (!valueRead)
                    {
                        try
                        {
                            int value = device.GetInteger(capID);
                            report.AppendLine($"    [INTEGER] Value: {value}");
                            valueRead = true;
                        }
                        catch { }
                    }

                    // Prova Boolean
                    if (!valueRead)
                    {
                        try
                        {
                            bool value = device.GetBoolean(capID);
                            report.AppendLine($"    [BOOLEAN] Value: {value}");
                            valueRead = true;
                        }
                        catch { }
                    }

                    // Prova Range
                    if (!valueRead)
                    {
                        try
                        {
                            var range = device.GetRange(capID);
                            if (range != null)
                            {
                                report.AppendLine($"    [RANGE] Min: {range.Min}, Max: {range.Max}, Current: {range.Value}");
                                valueRead = true;
                            }
                        }
                        catch { }
                    }

                    // Prova Float
                    if (!valueRead)
                    {
                        try
                        {
                            double value = device.GetFloat(capID);
                            report.AppendLine($"    [FLOAT] Value: {value}");
                            valueRead = true;
                        }
                        catch { }
                    }

                    // Prova String
                    if (!valueRead)
                    {
                        try
                        {
                            string value = device.GetString(capID);
                            if (!string.IsNullOrEmpty(value))
                            {
                                report.AppendLine($"    [STRING] Value: {value}");
                                valueRead = true;
                            }
                        }
                        catch { }
                    }

                    // Prova DateTime
                    if (!valueRead)
                    {
                        try
                        {
                            DateTime value = device.GetDateTime(capID);
                            report.AppendLine($"    [DATETIME] Value: {value:yyyy-MM-dd HH:mm:ss}");
                            valueRead = true;
                        }
                        catch { }
                    }

                    if (!valueRead)
                        report.AppendLine($"    [UNABLE TO READ] Value type not supported or null");
                }
                catch (Exception capEx)
                {
                    report.AppendLine($"\n[{testedCount}] {capID}");
                    report.AppendLine($"    [EXCEPTION] {capEx.Message}");
                }
            }

            report.AppendLine($"\n{new string('-', 80)}");
            report.AppendLine($"Summary: {supportedCount} / {testedCount} capabilities supported");
            report.AppendLine(new string('=', 80));
            report.AppendLine($"Report generated at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        }
        catch (Exception ex)
        {
            report.AppendLine($"CRITICAL ERROR: {ex.Message}");
            report.AppendLine(ex.StackTrace);
        }

        // Salva il report in un file TXT
        SaveReportToFile(report.ToString());
    }

    private void SaveReportToFile(string reportContent)
    {
        try
        {
            // Crea la cartella "Reports" se non esiste
            string reportsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "StopMotionPrj_WForms", "Reports");
            if (!Directory.Exists(reportsFolder))
            {
                Directory.CreateDirectory(reportsFolder);
            }

            // Genera il nome del file con data/ora
            string fileName = $"Nikon_Capabilities_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt";
            string filePath = Path.Combine(reportsFolder, fileName);

            // Scrivi il file
            File.WriteAllText(filePath, reportContent, Encoding.UTF8);

            Debug.WriteLine($"Report salvato in: {filePath}");
            MessageBox.Show($"Report salvato con successo!\n\nPercorso: {filePath}", "Report Capabilities");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Errore nel salvataggio del report:\n{ex.Message}", "Errore");
        }
    }
}