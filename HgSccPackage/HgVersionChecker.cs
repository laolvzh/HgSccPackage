//=========================================================================
// Copyright 2011 Sergey Antonov <sergant_@mail.ru>
// 
// This software may be used and distributed according to the terms of the
// GNU General Public License version 2 as published by the Free Software
// Foundation.
// 
// See the file COPYING.TXT for the full text of the license, or see
// http://www.gnu.org/licenses/gpl-2.0.txt
// 
//=========================================================================

using System.Windows.Forms;
using HgSccHelper;

namespace HgSccPackage
{
	//=============================================================================
	class HgVersionChecker
	{
		//-----------------------------------------------------------------------------
		public static bool CheckVersion(HgVersionInfo required_version)
		{
			HgVersionInfo found_version = new HgVersion().VersionInfo("");

			if (found_version == null)
			{
				var msg = "HgSccPackage 无法检查 Mercurial 客户端版本。\n" +
				"必须安装 Mercurial 客户端 (hg.exe) v" + required_version + " or higher installed.\n" + 
				"可从 mercurial.selenic.com 获取。";

				MessageBox.Show(msg, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}

			// Read last known hg version from HgSccPackage config

			HgVersionInfo last_known_version = KnownHgVersion.Get();

			if (	last_known_version == null
				||	last_known_version.CompareTo(required_version) < 0
				)
			{
				var ver = found_version;
				Logger.WriteLine("Hg version is: {0}", ver);

				if (ver.CompareTo(required_version) < 0)
				{
					var msg = "当前 Mercurial 版本为 v" + ver
							  + " installed, but HgSccPackage requires mercurial v"
							  + required_version + " or higher installed.\n"
							  + "是否仍要使用此 Mercurial 客户端？（不推荐）";

					var result = MessageBox.Show(msg, "询问", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
					if (result != DialogResult.Yes)
						return false;
				}

				KnownHgVersion.Set(required_version);
				return true;
			}

			return true;
		}
	}
}
