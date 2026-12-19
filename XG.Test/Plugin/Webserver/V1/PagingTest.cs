//
//  PagingTest.cs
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
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using XG.Plugin.Webserver.V1;

namespace XG.Test.Plugin.Webserver.V1
{
	[TestFixture]
	public class PagingTest
	{
		[Test]
		public void ParseDefaultsAndLimits()
		{
			int page, pageSize;
			Assert.IsNull(Paging.Parse(null, null, out page, out pageSize));
			Assert.AreEqual(1, page);
			Assert.AreEqual(50, pageSize);

			Assert.IsNull(Paging.Parse("3", " 20 ", out page, out pageSize));
			Assert.AreEqual(3, page);
			Assert.AreEqual(20, pageSize);

			Assert.IsNull(Paging.Parse("1", "100000", out page, out pageSize));
			Assert.AreEqual(500, pageSize);

			// the search asks Lucene for skip + take records, page * pageSize: 4294967 * 500 still fits an int
			Assert.IsNull(Paging.Parse("4294967", "500", out page, out pageSize));

			foreach (var pair in new[] { new[] { "0", null }, new[] { "-1", null }, new[] { "x", null }, new[] { null, "0" }, new[] { null, "abc" }, new[] { "4294968", "500" }, new[] { "2147483647", "500" } })
			{
				Assert.IsNotNull(Paging.Parse(pair[0], pair[1], out page, out pageSize), pair[0] + " " + pair[1]);
			}
		}

		[Test]
		public void CreateAPage()
		{
			var items = Enumerable.Range(1, 120).ToList();
			var page = Paging.Create(items, 3, 50, "name", Paging.Ascending);
			Assert.AreEqual(3, page.Page);
			Assert.AreEqual(50, page.PageSize);
			Assert.AreEqual("name", page.SortKey);
			Assert.AreEqual("ascending", page.SortDirection);
			Assert.AreEqual(120, page.TotalRecords);
			CollectionAssert.AreEqual(Enumerable.Range(101, 20), page.Records);

			var beyond = Paging.Create(items, 9, 50, null, null);
			Assert.AreEqual(120, beyond.TotalRecords);
			CollectionAssert.IsEmpty(beyond.Records);

			var mapped = page.Select(i => "#" + i);
			Assert.AreEqual(120, mapped.TotalRecords);
			Assert.AreEqual(20, mapped.Records.Count);
			Assert.AreEqual("#101", mapped.Records[0]);
		}

		[Test]
		public void SelectConvertsOnlyThePage()
		{
			int converted = 0;
			Func<int, int> convert = i => { converted++; return i; };
			Paging.Create(Enumerable.Range(1, 1000), 2, 10, null, null).Select(convert);
			Assert.AreEqual(10, converted);
		}

		[Test]
		public void JsonNames()
		{
			var json = (JObject)Json.Parse(Json.Serialize(Paging.Create(new[] { "a", "b" }, 1, 50, "time", Paging.Descending)));
			CollectionAssert.AreEquivalent(new[] { "page", "pageSize", "sortKey", "sortDirection", "totalRecords", "records" }, json.Properties().Select(p => p.Name));
			Assert.AreEqual("descending", (string)json["sortDirection"]);
			Assert.AreEqual(2, (int)json["totalRecords"]);
		}
	}
}
