using System.Globalization;

using File = TagLib.File;

namespace TaglibSharp.Tests;

/// <summary>
/// File.Create works out the mime type from the file name's extension, and that must not
/// depend on the current culture. Under Thai collation in ICU (.NET 5+ on Windows, and
/// everywhere on Linux/macOS) the period is ignorable, so a culture-sensitive search for
/// it finds nothing useful and every file is reported as "taglib/" (unsupported).
/// </summary>
[TestClass]
public class FileCreateCultureTest
{
	[TestMethod]
	[DataRow ("sample.jpg", typeof (TagLib.Jpeg.File))]
	[DataRow ("sample_gimp.png", typeof (TagLib.Png.File))]
	public void CreateUnderThaiCulture (string sampleName, Type expectedType)
	{
		var originalCulture = CultureInfo.CurrentCulture;
		try {
			CultureInfo.CurrentCulture = new CultureInfo ("th-TH");

			using var file = File.Create (TestPath.Samples + sampleName);

			Assert.IsInstanceOfType (file, expectedType);
		} finally {
			CultureInfo.CurrentCulture = originalCulture;
		}
	}
}
