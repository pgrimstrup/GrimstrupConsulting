---
title: Why a small business might actually need offline software
date: 2026-11-20
author: Paul Grimstrup
summary: Offline software earns its keep when a lost connection interrupts work that is expensive to postpone or repeat. How to decide what should keep working, and how to pilot it.
---

A sales rep pulls up outside a farm supply store and opens the ordering app. The customer wants to check what they bought last season and place this season’s order. The app shows a loading spinner. After another attempt, the rep writes the order in a notebook and promises to confirm it that afternoon.

Back at the office, someone has to enter the order, verify the product codes and call the customer about an item that’s out of stock. Everyone did their job. The software simply assumed that the connection would be available at the moment the work needed to happen.

That’s a fictional example, but it’s a useful way to frame a decision many small businesses face. Offline software earns its keep when a connection failure interrupts work that is expensive to postpone or repeat. The design decision is how much of that work can continue safely.

## Start with the cost of a failed connection

Before discussing frameworks or databases, follow the person doing the work. Where do they lose connectivity? What are they trying to finish at that moment? What happens when they can’t? A warehouse worker interrupted halfway through a stock count has a different problem from a sales rep who needs to look up a product description. A technician who must prove that an inspection was completed before leaving a site has another problem again.

Look at the workaround already in use. If staff take photos of forms, message orders to an office manager or reconcile a spreadsheet every Friday, trace the effort through to the person who cleans it up. The visible interruption might be brief. The follow-up might involve rekeying data, dealing with a transcription error or asking a customer to repeat information.

An online app can be the right fit when interruptions are rare and work can wait. A practical starting point is to log a few real interruptions and record both the time lost on site and the time spent recovering later. That gives you something concrete to compare with the cost of building, testing and supporting offline behaviour.

## Decide what staff can do without a connection

Offline access can mean reading a saved copy, keeping a draft or completing work that will be submitted later. Each supports a different business need.

| What staff need to do | What the software can support | What stays dependent on the server |
|---|---|---|
| Check product details during a visit | Show a downloaded catalogue and when it was refreshed | Fetch current product information and availability |
| Prepare an order with a customer | Save and reopen a draft on the device | Validate live pricing, credit and stock |
| Record a stock count or inspection | Save the completed record locally and queue it for submission | Accept it into the shared system and report any conflicts |

For the sales rep, a saved draft might solve most of the problem. The customer can review quantities and delivery details before the rep leaves. When connectivity returns, the app can submit the draft and show whether the order was accepted. A locally saved order and an accepted order are distinct states, with consequences for what the rep can promise.

One of the most helpful design conversations is about what staff should be able to say to the customer while offline. They might be able to say the order details have been recorded, with pricing and availability to be confirmed. That sentence gives the software team a clearer requirement than a brief that simply calls for offline mode.

## Make synchronisation visible

An offline-first design can read from a local data store and update it when the network is available. Changes made offline can go into a durable queue for later transmission. Google’s Android architecture guide describes local data sources, queued writes and conflict resolution. Those patterns apply to the design discussion even if the finished app runs on a desktop or in a browser. [Android Developers, Build an offline-first app](https://developer.android.com/topic/architecture/data-layer/offline-first)

Consider what happens when the server receives an order and the connection drops before the device receives the response. The device needs to try again. If the retry looks like a new order, the business may ship twice. One design is to give each submission a stable identifier and have the server return the original outcome when it receives that submission again. The app can then recover from an uncertain response while preserving a single order.

Give staff a clear view of what has happened. A status such as **Saved on this device**, **Waiting to send**, **Accepted** or **Needs attention** tells them more than a spinner. Let them reopen the work after restarting the app and see which items are still outstanding. An office administrator should be able to tell whether an order is pending on a device or already in the central system when the rep calls for help.

Synchronisation also needs a stopping rule. A short network failure can justify an automatic retry. A discontinued product or an expired price agreement requires a decision. Keep the original submission available, explain what needs fixing and identify who can resolve it. Otherwise, the queue becomes another place to lose an order.

## Resolve conflicts using business rules

Picture two staff members offline at the same time. One changes a customer’s shipping address. The other raises an order using the old address. There’s no universal answer to what should happen when both reconnect. Should the order keep the address agreed during the visit? Should the app ask someone to confirm the destination? The right answer depends on what a shipping address on an order means to that business.

Some records lend themselves to automatic handling. An inspection note can often be added as a separate entry with its own author and timestamp. An edit to an order quantity may need a version check and a prompt if someone else changed the order. A stock reservation belongs with the system that knows current availability. Treating those cases alike would make the software simpler to describe and harder to trust.

Work through concrete examples with the people who handle exceptions now. Ask when they would accept the newer value, when they would keep both, and when they would call the customer. Agree who should see a conflict and what information they need to resolve it. Those answers become acceptance tests as well as implementation rules.

## Choose a platform that fits the work

A browser app can support offline workflows, especially if staff already use it across different devices. Plan for how it will store working data and what happens when that storage fills up or is cleared. Browser storage is generally best effort by default. A web app can request persistent storage, subject to browser behaviour, and users can still remove stored data. Test on the browsers and devices people will use in the field. [MDN, Storage quotas and eviction criteria](https://developer.mozilla.org/en-US/docs/Web/API/Storage_API/Storage_quotas_and_eviction_criteria)

An installed desktop or mobile app is also worth considering if staff spend long periods offline, keep substantial local data or work with device-specific equipment. That choice brings practical obligations around installation, updates and support. For a .NET project, the useful starting point is the device and workflow, followed by the kind of app that fits them.

Every platform needs a policy for what data goes onto the device. A rep may need records for assigned accounts and a working catalogue. Consider how long those copies are needed, how the company handles a lost device and what should happen to unsent work when access is revoked. Discuss those cases alongside the offline features so the business understands what staff can recover and what remains exposed.

## Pilot one workflow before expanding

Pick a job that already causes avoidable follow-up, such as drafting an order during a visit. Give a small group of staff a way to download the required records, create a draft, see its status and resolve a rejected submission. Ask them to try it in the same conditions that cause problems today.

Then test the awkward moments deliberately. Disconnect during submission. Restart the device with work in the queue. Change a price while a draft is offline. Submit the same request twice. Pick up an unsent order after the app updates. For each case, ask whether staff can tell what happened, what they can safely tell the customer and who owns the next step.

Compare the pilot with the old workflow. Did staff finish more visits without needing a callback? Did the office do less rekeying? Were incomplete submissions easy to find? Keep track of any new support work, too. A good pilot shows whether the burden on the business actually fell and gives you a basis for deciding whether to extend offline support to another task.

For the rep outside the farm supply store, the goal is straightforward. They should be able to capture the order while the customer is there, explain what still needs confirmation and trust that the draft will be waiting when the device comes back online. If the software can do that predictably, offline support has solved a business problem worth paying for.
