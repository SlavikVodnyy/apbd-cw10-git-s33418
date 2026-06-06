OnInitializedAsync runs when the component is initialized and is good for data needed once. OnParametersSetAsync runs when component parameters are supplied or changed, so it is better for loading data based on route parameters like /students/{id}.

The DOM elements exist only after rendering. JS modules or browser APIs that depend on rendered output should be used in OnAfterRenderAsync, often guarded with firstRender.

A Singleton is shared by all users and circuits. User-specific state registered as Singleton can leak data between users, so this app uses scoped state for observed students.

A typed client centralizes endpoint URLs, serialization, and error behavior. Components stay focused on UI state instead of repeating HTTP details.

NavLink understands Blazor routing and adds an active CSS class when its route matches the current URL.

It lets a reusable component receive a template for each item. DataTable<TItem> uses it to render different row layouts for students and courses.

JS Interop makes sense for browser features Blazor does not directly provide, such as clipboard access. Normal UI state, validation, and navigation should stay in Blazor.

ErrorBoundary prevents a rendering exception in one fragment from breaking the whole page. It should not replace normal business error handling such as readable API error messages.