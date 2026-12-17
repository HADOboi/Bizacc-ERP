using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using Saxon.Api;

namespace ZatcaEaseOnboard.Utilities
{
	// Token: 0x0200000C RID: 12
	internal static class SchematronValidator
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00002B4C File Offset: 0x00000D4C
		internal static SchematronResult ValidateSchematrons(XmlDocument eInvoice, string xslContent)
		{
			SchematronResult schematronResult;
			using (new OutputSink())
			{
				using (MemoryStream xmlStream = new MemoryStream())
				{
					eInvoice.Save(xmlStream);
					xmlStream.Flush();
					xmlStream.Position = 0L;
					XsltCompiler compiler = new Processor().NewXsltCompiler();
					using (StringReader xslReader = new StringReader(xslContent))
					{
						SchematronResult result = new SchematronResult();
						XsltTransformer xsltTransformer = compiler.Compile(xslReader).Load();
						XdmDestination chainResult = new XdmDestination();
						xsltTransformer.SetInputStream(xmlStream, new Uri(Path.GetTempPath()));
						xsltTransformer.Run(chainResult);
						XdmNode xdmNode = chainResult.XdmNode;
						HashSet<string> seenErrorIds = new HashSet<string>();
						HashSet<string> seenWarningIds = new HashSet<string>();
						foreach (XdmNode xdmNode2 in xdmNode.Children())
						{
							foreach (XdmNode childNode in xdmNode2.Children())
							{
								if (childNode.NodeName != null && "failed-assert".Equals(childNode.NodeName.LocalName))
								{
									string text;
									if (childNode == null)
									{
										text = null;
									}
									else
									{
										string attributeValue = childNode.GetAttributeValue("flag");
										text = ((attributeValue != null) ? attributeValue.Trim() : null);
									}
									string flag = text;
									string text2;
									if (childNode == null)
									{
										text2 = null;
									}
									else
									{
										string attributeValue2 = childNode.GetAttributeValue("id");
										text2 = ((attributeValue2 != null) ? attributeValue2.Trim() : null);
									}
									string id = text2;
									if (flag == null || flag.ToLower().Trim().Equals("error"))
									{
										if (!seenErrorIds.Contains(id))
										{
											SchematronValidator.AddMessage(childNode, seenErrorIds, id, result.Errors, flag);
										}
									}
									else if (!seenWarningIds.Contains(id))
									{
										SchematronValidator.AddMessage(childNode, seenWarningIds, id, result.Warnings, flag);
									}
								}
							}
						}
						xmlStream.Close();
						schematronResult = result;
					}
				}
			}
			return schematronResult;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002DA8 File Offset: 0x00000FA8
		private static void AddMessage(XdmNode childNode, HashSet<string> seenIds, string id, List<string> messages, string flag)
		{
			seenIds.Add(id);
			string text;
			if (childNode == null)
			{
				text = null;
			}
			else
			{
				IEnumerable<XdmNode> enumerable = childNode.Children();
				if (enumerable == null)
				{
					text = null;
				}
				else
				{
					IQueryable<XdmNode> queryable = enumerable.AsQueryable<XdmNode>();
					if (queryable == null)
					{
						text = null;
					}
					else
					{
						IQueryable<XdmNode> queryable2 = queryable.Where((XdmNode y) => y.NodeName.LocalName == "text");
						if (queryable2 == null)
						{
							text = null;
						}
						else
						{
							XdmNode xdmNode = queryable2.FirstOrDefault<XdmNode>();
							text = ((xdmNode != null) ? xdmNode.StringValue.Trim() : null);
						}
					}
				}
			}
			string errorMessage = text;
			string message = string.Concat(new string[] { "[", flag, "] CODE: ", id, ", MESSAGE: ", errorMessage });
			messages.Add(message);
		}
	}
}
