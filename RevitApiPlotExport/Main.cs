using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiPlotExport
{
    [Transaction(TransactionMode.Manual)]
    public class Main : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication uiApplication = commandData.Application;
            UIDocument uIDocument = uiApplication.ActiveUIDocument;
            Document document = uIDocument.Document;


            //экспорт ifc
            //using (var ts = new Transaction(document, "ifc"))
            //{
            //    ts.Start();
            //    IFCExportOptions IFCOptions = new IFCExportOptions();

            //    string folder = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            //    string name = "new_ifc";

            //    document.Export(folder, name, IFCOptions);
            //    ts.Commit();
            //}

            //экспорт nwc
            //NavisworksExportOptions exportOptions = new NavisworksExportOptions();
            //string folder = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            //string name = "new.nwc";

            //document.Export(folder, name, exportOptions);

            //экспорт jpg           
            //using (var ts = new Transaction(document, "jpg"))
            //{
            //    ts.Start();

            //    ViewPlan viewPlan = new FilteredElementCollector(document)
            //                        .OfClass(typeof(ViewPlan))
            //                        .Cast<ViewPlan>()
            //                        .FirstOrDefault(v => v.ViewType == ViewType.FloorPlan &&
            //                                            v.Name.Equals("Level 1"));
            //    ImageExportOptions JPGOptions = new ImageExportOptions();
            //    JPGOptions.FilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "new.jpg");                
            //    JPGOptions.ExportRange = ExportRange.SetOfViews;
            //    JPGOptions.SetViewsAndSheets(new List<ElementId> { viewPlan.Id });

            //    document.ExportImage(JPGOptions);              

            //    ts.Commit();
            //}


            return Result.Succeeded;
        }
    }
}
