using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Windows.Storage;

namespace RecipeCalculator
{
	public static class Utils
	{
		public static bool IsFileSystemAccessEnabled()
		{
			return IsFileSystemAccessEnabled(true).Result;
		}

		public static Task<bool> IsFileSystemAccessEnabledAsync()
		{
			return IsFileSystemAccessEnabled(false);
		}

		public static bool IsDirectoryExists(string path)
		{
			return IsDirectoryExists(path, true).Result;
		}

		public static Task<bool> IsDirectoryExistsAsync(string path)
		{
			return IsDirectoryExists(path, false);
		}

		private static async Task<bool> IsFileSystemAccessEnabled(bool synchronous)
		{
			try
			{
				var test = System.IO.Directory.EnumerateFileSystemEntries("..");
				var task = StorageFolder
					.GetFolderFromPathAsync(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData))
					.AsTask();
				if (synchronous)
					task.Wait();
				else
					await task;
				return true;
			}
			catch (Exception e)
			{
				return false;
			}
		}
		private static async Task<bool> IsDirectoryExists(string path, bool synchronous)
		{
			try
			{
				return Directory.Exists(path);
				var task = StorageFolder.GetFolderFromPathAsync(path).AsTask();
				if (synchronous)
				{
					task.Wait();
					if (Directory.Exists(path))
						return true;
					return task.Result != null;
				}
				else
				{
					return (await task != null);
				}

			}
			catch (Exception e)
			{
				return false;
			}
		}
	}
}
