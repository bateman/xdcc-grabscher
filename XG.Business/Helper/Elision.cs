//
//  Elision.cs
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
using System.Linq;

namespace XG.Business.Helper
{
	/// <summary>
	/// Italian titles drop the vowel of an article or preposition before another vowel and
	/// write an apostrophe: L'esorcista, Dell'amore, Un'altra. Sonarr and Radarr search
	/// without the apostrophe ("lesorcista"), release names keep the words apart
	/// ("L.Esorcista"). Which "l" + vowel word is such a joint can not be told ("lago" is
	/// not "l'ago"), so the split word is only ever tried next to the joined one.
	/// </summary>
	public static class Elision
	{
		// the longest first: "dellamore" is dell + amore, not d + ellamore
		static readonly string[] Prefixes = { "quest", "quell", "dall", "dell", "nell", "sull", "all", "un", "l", "d" };
		const string Vowels = "aeiouh\u00e0\u00e8\u00e9\u00ec\u00f2\u00f9";
		// what is left must still be a word: "lei" stays whole
		const int MinRest = 3;

		/// <summary>
		/// The word without the article or preposition it may start with, null when it can
		/// not start with one.
		/// </summary>
		public static string Strip(string aWord)
		{
			// "l'esorcista" typed with its apostrophe is the same word
			string word = (aWord ?? "").Replace("'", "").Replace("\u2019", "").ToLowerInvariant();
			foreach (string prefix in Prefixes)
			{
				if (word.Length >= prefix.Length + MinRest && word.StartsWith(prefix, StringComparison.Ordinal) && Vowels.IndexOf(word[prefix.Length]) >= 0)
				{
					return word.Substring(prefix.Length);
				}
			}
			return null;
		}

		/// <summary>
		/// The words of a query, separated by spaces, with every such word split; null when
		/// no word changes.
		/// </summary>
		public static string StripAll(string aQuery)
		{
			var words = (aQuery ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			var stripped = words.Select(w => Strip(w) ?? w).ToArray();
			return stripped.SequenceEqual(words) ? null : string.Join(" ", stripped);
		}
	}
}
