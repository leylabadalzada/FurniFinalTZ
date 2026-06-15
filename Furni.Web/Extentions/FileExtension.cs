namespace Furni.Web.Extentions
{
    public static class FileExtension
    {
        public static string UploadFile(this IFormFile file, string root, string path) //burada olan this keyword sayesinde biz...
        {
            var filename = $"{Guid.NewGuid()}{file.FileName}"; //bu ise seklin adinin unikalligi ucun.
            var fullPath = Path.Combine(root, path, filename); //bu qovluq icinde seklin yerini ve adini gostermek ucundur. Mes, images/products/test.png kimi
            var stream = new FileStream(fullPath, FileMode.Create);
            file.CopyTo(stream); //burada hemin fayli gosterdiyimiz unvana yukleyir.
            return filename; //bunu da bazada saxlamaq ucun geri qaytaririq.
        }//ela. seklimiz yuklendi ve linkimiz isledi.
    }
}
