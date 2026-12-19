//
//  LiveSearch.cs
//  This file is part of XG - XDCC Grabscher
//  http://www.larsformella.de/lang/en/portfolio/programme-software/xg
//
//  This program is free software; you can redistribute it and/or modify
//  it under the terms of the GNU General Public License as published by
//  the Free Software Foundation; either version 2 of the License, or
//  (at your option) any later version.
//
//  This program is distributed in the hope that it will be useful,
//  but WITHOUT ANY WARRANTY; without even the implied warranty of
//  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
//  GNU General Public License for more details.
//
//  You should have received a copy of the GNU General Public License
//  along with this program; if not, write to the Free Software
//  Foundation, Inc., 59 Temple Place, Suite 330, Boston, MA 02111-1307 USA
//

using System;
using System.Collections.Generic;

namespace XG.Business.Helper
{
	/// <summary>
	/// Asks the bots of the networks with a live search for a title.
	/// </summary>
	public interface ILiveSearchProvider
	{
		/// <summary>
		/// Returns when the bots answered or after aMaxWait; the packets they named are in the model then.
		/// </summary>
		/// <param name="aTitle">the words of the search</param>
		/// <param name="aCategories">tv, movies, or empty for every bot group</param>
		void Search(string aTitle, ICollection<string> aCategories, TimeSpan aMaxWait);
	}

	/// <summary>
	/// Lets the webserver plugin ask the IRC plugin for a live search, without knowing it.
	/// </summary>
	public static class LiveSearch
	{
		static volatile ILiveSearchProvider _provider;

		/// <summary>
		/// Set by the IRC plugin while it runs; null means no live search.
		/// </summary>
		public static ILiveSearchProvider Provider
		{
			get { return _provider; }
			set { _provider = value; }
		}

		public static void Search(string aTitle, ICollection<string> aCategories, TimeSpan aMaxWait)
		{
			var provider = _provider;
			if (provider != null)
			{
				provider.Search(aTitle, aCategories, aMaxWait);
			}
		}
	}
}
