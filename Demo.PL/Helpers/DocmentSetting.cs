using System.IO;

namespace Demo.PL.Helpers
{
    public static class DocmentSetting
    {
        //upload
        public static string UploadFile(IFormFile file, string Flodername)
        {
            //1.Get Located Folder Path
            //string FloderPath= "D:\\.net\\MVC_project\\MVC_ProjectSloution\\Demo.PL\\wwwroot\\Files\\Images\\"
            //string FloderPath =Directory.GetCurrentDirectory()+ "\\wwwroot\\Files\\"+Flodername;
            string FloderPath=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\Files",Flodername);

            //2.Get File Name and Make it Unique
            //string FileName=Guid.NewGuid()+file.FileName;
            string FileName = $"{Guid.NewGuid()}{file.FileName}";
            //3.Get File Path[Folder Path + FileName]
            string FilePath=Path.Combine(FloderPath,FileName);
            //4.Save File As Streams
            using var Fs = new FileStream(FilePath, FileMode.Create);
            file.CopyTo(Fs);
            //5.Return File Name
            return FileName;


        }
        //delete
        public static void deleteFile(string filename,string Flodername) 
        {
            //  1.Get File Path
            string Filepath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", Flodername, filename);
            // 2.Check if File Exists Or Not
            if (File.Exists(Filepath))
            {
                // If Exists Remove It
                File.Delete(Filepath);
            }
               
            
            

        }
    }
}
