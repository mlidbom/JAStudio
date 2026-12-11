using System;
using System.Collections.Generic;

namespace JAStudio.Core.Studying;

/// <summary>
/// JAStudio asked the SRS, the spaced repetition system, for something while it can't be used, and nothing was changed in it. In Anki: while Anki<br/>
/// isn't running or has no profile open, while its own sync is under way, or while it has another collection open than the one JAStudio works<br/>
/// with. It's no bug: a person is told why (<see cref="Why"/>), and can try again once it can be used.
/// </summary>
/// <remarks>
/// JAStudio needs no spaced repetition system to run (Magnus, 2026-12-11: "JAStudio considers Anki an entirely optional studying addon, NOT a required<br/>
/// runtime dependency"). What is about the spaced repetition system by nature, such as opening a note in its browser, fails with this while it can't<br/>
/// be used, and the UI tells the person so, rather than reporting a failure.
/// </remarks>
public class SRSCannotBeUsedNowException : Exception
{
   /// <param name="why">Why the spaced repetition system can't be used now, in words for a person, which is also the exception's message.</param>
   /// <param name="howItShowed">The failure that showed it, such as a refused connection, if any.</param>
   public SRSCannotBeUsedNowException(string why, Exception? howItShowed = null) : this(why, message: why, howItShowed) {}

   /// <param name="why">Why the spaced repetition system can't be used now, in words for a person.</param>
   /// <param name="message">The exception's message, which says more than <paramref name="why"/>, for the log.</param>
   /// <param name="howItShowed">The failure that showed it, such as a refused connection, if any.</param>
   protected SRSCannotBeUsedNowException(string why, string message, Exception? howItShowed) : base(message, howItShowed) => Why = why;

   /// <summary>Why the spaced repetition system can't be used now, in words for a person.</summary>
   public string Why { get; }

   /// <summary>
   /// The <see cref="SRSCannotBeUsedNowException"/> that caused <paramref name="failure"/>: it itself, or one it wraps, as a background task's<br/>
   /// <see cref="AggregateException"/> or a reflected call's <see cref="System.Reflection.TargetInvocationException"/> does. Null when none did.
   /// </summary>
   public static SRSCannotBeUsedNowException? AmongTheCausesOf(Exception failure) => failure switch
   {
      SRSCannotBeUsedNowException cannotBeUsedNow => cannotBeUsedNow,
      AggregateException aggregate => FirstAmong(aggregate.InnerExceptions),
      { InnerException: {} cause } => AmongTheCausesOf(cause),
      _ => null
   };

   static SRSCannotBeUsedNowException? FirstAmong(IEnumerable<Exception> failures)
   {
      foreach(var failure in failures)
         if(AmongTheCausesOf(failure) is {} cannotBeUsedNow) return cannotBeUsedNow;
      return null;
   }
}
