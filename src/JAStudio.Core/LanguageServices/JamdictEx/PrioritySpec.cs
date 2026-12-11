using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace JAStudio.Core.LanguageServices.JamdictEx;

public class PrioritySpec
{
   //review: no set holds nf10, nf20 or nf40, though JMdict's frequency tags run from nf01 to nf48, so a word tagged with one of those three
   //   gets no priority from its frequency. Intended, or ranges meant to meet?
   static readonly HashSet<string> FrequencyMaximum = Enumerable.Range(1, 9).Select(num => $"nf{num:D2}").ToHashSet();
   static readonly HashSet<string> FrequencyHigh = Enumerable.Range(11, 9).Select(num => $"nf{num}").ToHashSet();
   static readonly HashSet<string> FrequencyMedium = Enumerable.Range(21, 19).Select(num => $"nf{num}").ToHashSet();
   static readonly HashSet<string> FrequencyLow = Enumerable.Range(41, 19).Select(num => $"nf{num}").ToHashSet();

   static readonly HashSet<string> TagsMaximum = ["ichi1"];
   static readonly HashSet<string> TagsHigh = ["news1", "spec1"];
   static readonly HashSet<string> TagsMedium = ["news2", "spec2"];

   public IReadOnlySet<string> Tags { get; }
   public string PriorityString { get; }
   public int Priority { get; }

   public PrioritySpec(HashSet<string> tags)
   {
      Tags = tags;

      if(tags.Overlaps(TagsMaximum))
      {
         PriorityString = "priority_maximum";
         Priority = 1;
      } else if(tags.Overlaps(TagsHigh))
      {
         PriorityString = "priority_high";
         Priority = 11;
      } else if(tags.Overlaps(TagsMedium))
      {
         PriorityString = "priority_medium";
         Priority = 21;
      } else if(tags.Overlaps(FrequencyMaximum))
      {
         PriorityString = "priority_maximum";
         var tag = tags.Intersect(FrequencyMaximum).First();
         Priority = int.Parse(tag[^1..], CultureInfo.InvariantCulture); // the actual number from the nf tag
      } else if(tags.Overlaps(FrequencyHigh))
      {
         PriorityString = "priority_high";
         var tag = tags.Intersect(FrequencyHigh).First();
         Priority = int.Parse(tag[^2..], CultureInfo.InvariantCulture); // the actual number from the nf tag
      } else if(tags.Overlaps(FrequencyMedium))
      {
         PriorityString = "priority_medium";
         var tag = tags.Intersect(FrequencyMedium).First();
         Priority = int.Parse(tag[^2..], CultureInfo.InvariantCulture); // the actual number from the nf tag
      } else if(tags.Overlaps(FrequencyLow))
      {
         PriorityString = "priority_low";
         var tag = tags.Intersect(FrequencyLow).First();
         Priority = int.Parse(tag[^2..], CultureInfo.InvariantCulture); // the actual number from the nf tag
      } else
      {
         PriorityString = "priority_low";
         Priority = 50;
      }
   }
}
