# Recipes

## List
`Index` action: `_context.Books.ToList()` fetches the rows (EF runs the SELECT) and passes the list to the view. The view has `@model List<Book>` and an `@foreach` that writes one table row per book.

## Create
Two actions. GET `Create` shows an empty form. POST `Create` receives a view model, checks `ModelState.IsValid`, builds a `Book`, calls `Add` and `SaveChanges()` (the INSERT runs here), then redirects to the list.

## Change a row (Mark as read)
Each row has a small form with a hidden `id` input and a button. The POST action finds the row by `id` and its current status, changes one property, calls `SaveChanges()` (the UPDATE runs here), then redirects.

## Delete
Same as above, but the action calls `Remove` instead of changing a property. The form's `onsubmit="return confirm(...)"` asks "are you sure?" in the browser before anything is sent.

## Edit
Two actions. GET `Edit(int id)` finds the row and shows a form already filled in. POST `Edit` finds the row again using the hidden `Id`, copies the new values onto it, calls `SaveChanges()`, then redirects. Without the hidden Id the POST can't find the row.