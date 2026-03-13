using System.IO;
using System.Reflection;

namespace WxwUtil.Core {
    public static class PathHelper {
        public static readonly string AppDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        public static string GetPath(params string[] parts){
            return Path.Combine(AppDirectory, Path.Combine(parts));
        }
    }
}
