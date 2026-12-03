---
title: The five stages of maintaining someone else's code, until you check Git blame
date: 2026-11-27
author: Paul Grimstrup
summary: A fictional maintenance story about a suspicious workaround, a deceptively simple ticket and the urge to rewrite everything, and what the history of a line of code can tell you first.
---

The following is a fictional maintenance story. The suspicious workaround, the deceptively simple ticket and the urge to rewrite everything are available in most backlogs.

## 1. Disbelief

The ticket says orders sometimes disappear from the warehouse dashboard. You open the importer and find that it adds a minute to the timestamp on every order from one customer. The operation lives in a method called `NormaliseOrder`, which seems like an ambitious name for making time less accurate.

You read the method again, in case the second reading reveals a hidden dimension of computer science. It does reveal a comment: `// Temporary until the supplier fixes the export.`

The comment is old enough to have outlasted the supplier's account manager, the application’s original hosting arrangement and several definitions of “temporary”. There is no ticket number. There is, however, a unit test called `NormaliseOrder_Works`. It checks that the result exists.

You begin to suspect the ticket is going to take longer than the estimate you gave while accepting it.

## 2. The premature rewrite

The obvious solution is to delete the adjustment and use the timestamp the supplier sends. You start a branch. By the time the coffee is ready, the branch also contains a new interface for parsing timestamps, a proposed folder structure and a plan to remove three dependencies.

This is the most enjoyable part of a maintenance task. The design is clean because it has yet to encounter an actual order. Every input in your new tests has a time zone, a stable external ID and the courtesy to arrive once.

Then you find two sample files attached to an old support ticket. Both contain orders at exactly the same time. The newer file has a column you’ve never seen before. The older one has a column that appears only in the header. Your new parser gives a very precise answer to a much simpler question.

You close the architecture diagram and look up the line that adds the minute.

## 3. The discovery

Git blame annotates the lines in a file with the commits and authors Git attributes them to. Use `-L` to narrow the output to the lines under investigation. If the first result is a formatting pass, `-w` ignores whitespace differences. If a refactor moved or copied the code, `-M` can help trace movement within a file and `-C` can look across files. [Git’s documentation for git blame](https://git-scm.com/docs/git-blame)

```shell
git blame -w -L 82,92 -- src/Orders/OrderImporter.cs
```

There you are. Your name, your email address and a commit message that reads `Fix supplier import`. It has the confidence of someone who believed the people of the future would have no questions.

You open the commit. The timestamp adjustment arrived alongside changes to the dashboard query and an import job. The commit date lines up with the week the warehouse moved to a new dispatch system. A link in the pull request leads back to an incident report, where you discover that the timestamp adjustment was the least interesting thing happening that week.

At this point, blame has done its job. You have a place to start looking for the reason behind the change. The useful evidence is in the surrounding diff, the support records and the behaviour you can still reproduce.

## 4. Reconstructing the decision

The old supplier feed exported timestamps rounded to the minute. The dashboard queried for orders newer than the timestamp of the last one it had seen. An order imported later with the same timestamp could fall behind that cursor. Adding a minute temporarily moved some late imports into the next poll, though two arrivals could still collide. You had bought the warehouse time to get through a dispatch backlog.

The supplier now includes a stable order ID. The dashboard could use that ID to recognise an order, but it still needs a reliable way to discover new imports. You decide to give it a cursor based on the order in which the application records dashboard events. Each import and its event are saved together. The order’s original timestamp stays available for reporting and display.

A regression test now starts with two orders that share a source timestamp. The second lands after the dashboard has already polled. Under the old behaviour it can disappear. With the revised cursor, both show up. A separate test covers repeated delivery of the same external order ID, because a warehouse that loses orders has little enthusiasm for a warehouse that duplicates them.

The old workaround still needs a careful exit. Existing rows carry adjusted timestamps. You leave historical values alone for this release and rebuild the dashboard’s starting position when the new cursor goes live. Fixing old reporting data can have its own decision and its own review.

## 5. Leaving a trail for the next person

Your pull request explains what triggered the workaround, what now makes it obsolete and where the regression test lives. It includes the original incident reference and a note about the existing rows. The reviewer can follow the reasoning without reconstructing an incident from a date and an unhelpful commit message.

Then you delete the timestamp abstraction from your branch. Its entire job was to make a hypothetical future system easier to build. The actual system needed a reliable definition of “new”.

The next time you find an alarming line of code, check its history before giving it a personality. You might discover a shortcut, a deadline or a customer constraint that has since gone away. Occasionally, you will discover all three and recognise the email address.

If you’re lucky, past you left a test that fails for a useful reason. If you’re especially lucky, past you also left a ticket number.
