using System.Collections.Generic;
using System.IO;
using DocumentMigrationTool.Common;

namespace DocumentMigrationTool.Verification
{
    static class HtmlBuilder
    {
        private static FileStream m_htmlFile;
        private static StreamWriter m_streamWriter;

        public static void Initialise()
        {
            m_htmlFile = new FileStream(
                Path.GetFileNameWithoutExtension(Output.GenerateLogFilename("MigrationReport")) + ".html", FileMode.Create);
            m_streamWriter = new StreamWriter(m_htmlFile);

            m_streamWriter.WriteLine(@"<!doctype html>
<html>
<head>
    <title>Results</title>
    <style>
        table {
            border: 1px solid;
            border-collapse: collapse;
        }
        table td, table th {
            border: 1px solid;
            
        }
    </style>
</head>
<body>
    <h1>Migration Report</h1>
    <table>
        <thead>
            <tr>
                <th>Database File ID</th>
                <th>Database File Name</th>
                <th>Associated Revision Document Number</th>
                <th>Associated Revision Status</th>
                <th>Associated Document Originator</th>
                <th>File Converts to PDF</th>
                <th>Migration Draft Status</th>
                <th>Migration Published Status</th>
            </tr>
        </thead>
        <tbody>");
        }

        public static void WriteLine(VerificationResult verificationResult)
        {
            m_streamWriter.WriteLine(@"
            <tr>
                <td>{0}</td>
                <td>{1}</td>
                <td>{2}</td>
                <td>{3}</td>
                <td>{4}</td>
                <td>{5}</td>
                <td>{6}</td>
                <td>{7}</td>
            </tr>",
                    verificationResult.DatabaseFileId,
                    verificationResult.DatabaseFileName,
                    verificationResult.AssociatedRevisionNumber,
                    verificationResult.AssociatedRevisionStatus,
                    verificationResult.OriginatorName,
                    verificationResult.ConvertsToPdf,
                    verificationResult.MigrationDraftStatus,
                    verificationResult.MigrationPublishedStatus);

            m_streamWriter.Flush();
        }

        public static void Close()
        {
            m_streamWriter.WriteLine(@"</tbody>
</table>
</body>
</html>");

            m_streamWriter.Close();
            m_htmlFile.Close();
        }
    }
}
