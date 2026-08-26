using System; 
using System.IO; 
using System.Threading.Tasks;
using NQDI.Services.PdfGenerator.Core.Models;
using Spire.Doc;

namespace NQDI.Services.PdfGenerator.Core.Helpers
{
    class DocxToPdfConverterHelper
    {
        public static async Task<string> ConvertDocxToPfd(string docxFilePath)
        {

            string pdfFilePath = Path.ChangeExtension(docxFilePath, RepositoryConstants.PdfExtension);

            Document document = new Document();
            document.LoadFromFile(docxFilePath);

            //Convert Word to PDF
            document.SaveToFile(pdfFilePath , FileFormat.PDF);
             
             return pdfFilePath;
            
            //object readOnly = false;
            //object isVisible = false;
            //object objFalse = false;
            //object Save = false;
            //object missing = System.Reflection.Missing.Value;
            //object objMiss = Type.Missing;
            //object sourceFile = (object)docxFilePath;
            //Document wordDocument = null;
            //Application appWord = null;
            //try
            //{

            //    string pdfFilePath = Path.ChangeExtension(docxFilePath, RepositoryConstants.PdfExtension);                 
            //    appWord = new Application();
            //    appWord.Visible = false;
            //    wordDocument = appWord.Documents.Open(ref sourceFile,
            //                        ref missing, ref readOnly, ref missing, ref missing,
            //                        ref missing, ref missing, ref missing, ref missing, ref missing,
            //                        ref missing, ref isVisible, ref missing, ref missing, ref missing, ref missing);               
            //    wordDocument.ExportAsFixedFormat(
            //                pdfFilePath,
            //                ExportFormat: WdExportFormat.wdExportFormatPDF,
            //                OpenAfterExport: false,
            //                OptimizeFor: WdExportOptimizeFor.wdExportOptimizeForPrint,
            //                Range: WdExportRange.wdExportAllDocument,
            //                From: 0,
            //                To: 0,
            //                Item: WdExportItem.wdExportDocumentContent,
            //                IncludeDocProps: true,
            //                KeepIRM: true,
            //                CreateBookmarks: WdExportCreateBookmarks.wdExportCreateWordBookmarks,
            //                DocStructureTags: true,
            //                BitmapMissingFonts: true,
            //                UseISO19005_1: false,
            //                FixedFormatExtClassPtr: ref objMiss);
            //    return pdfFilePath;
            //}
            //catch (Exception ex)
            //{

            //    return null; // throw new DocxToPdfConversionFailureException(ex);
            //}
            //finally
            //{
            //    if (wordDocument != null)
            //        wordDocument.Close();
            //    if (appWord != null)
            //        appWord.Quit();
            //}
        }
    }
}
