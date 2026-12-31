//=========================================================================
// Copyright 2009 Sergey Antonov <sergant_@mail.ru>
//
// This software may be used and distributed according to the terms of the
// GNU General Public License version 2 as published by the Free Software
// Foundation.
//
// See the file COPYING.TXT for the full text of the license, or see
// http://www.gnu.org/licenses/gpl-2.0.txt
//
//=========================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Input;

namespace HgSccHelper.UI
{
	static class Commands
	{
		//-----------------------------------------------------------------------------
		public static RoutedUICommand AnnotateCommand = new RoutedUICommand("文件注释",
			"Annotate", typeof(Commands));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand ArchiveCommand = new RoutedUICommand("归档",
			"Archive", typeof(Commands));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand BundleCommand = new RoutedUICommand("打包",
			"Bundle", typeof(Commands));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand CloneCommand = new RoutedUICommand("克隆",
			"Clone", typeof(Commands));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand FileHistoryCommand = new RoutedUICommand("文件历史",
			"FileHistory", typeof(Commands));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand DiffParent1Command = new RoutedUICommand("与父版本 1 比较",
			"DiffParent1", typeof(Commands));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand DiffParent2Command = new RoutedUICommand("与父版本 2 比较",
			"DiffParent2", typeof(Commands));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand DiffPreviousCommand = new RoutedUICommand("与上一版本比较",
			"DiffPrevious", typeof(Commands));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand DiffTwoRevisionsCommand = new RoutedUICommand("比较两个修订版本",
			"DiffTwoRevisions", typeof(Commands));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand GrepCommand = new RoutedUICommand("搜索",
			"Grep", typeof(Commands));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand MergeCommand = new RoutedUICommand("合并",
			"Merge", typeof(Commands));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand StopCommand = new RoutedUICommand("停止",
			"Stop", typeof(CloneWindow));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand TagsCommand = new RoutedUICommand("添加/移除标签",
			"Tags", typeof(Commands));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand BookmarksCommand = new RoutedUICommand("书签",
			"Bookmarks", typeof(Commands));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand RebaseCommand = new RoutedUICommand("变基",
			"Rebase", typeof(Commands));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand UpdateCommand = new RoutedUICommand("更新到修订版本",
			"Update", typeof(Commands));

		//-----------------------------------------------------------------------------
		public static RoutedUICommand ViewFileCommand = new RoutedUICommand("查看文件",
			"ViewFile", typeof(Commands));
	}
}
