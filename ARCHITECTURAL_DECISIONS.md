# Architectural Decisions Log
## AI-Care Platform Core & Global Admin Portal

**Date:** November 20, 2025  
**Context:** Overnight enhancement session while user sleeps  
**Principle:** Best sustainable architectural solutions, no shortcuts

---

## Decision Log

### Session Start
- **Time:** 22:17 GMT+2
- **Starting Point:** Checkpoint ac6d0c04 - Complete admin portal with authentication, LLM config, all CRUD screens
- **Goal:** Enhance to production-ready state with advanced features

---

## Phase 1: Admin Portal Enhancement

### Decisions to be logged here as work progresses...



### Decision 1: Custom Hook for Table Filtering (22:22 GMT+2)

**Problem:** Need to add search and filtering to 9 CRUD screens consistently.

**Options Considered:**
1. Copy-paste search logic to each screen (fast but unmaintainable)
2. Automated script to inject code (attempted, caused TypeScript errors)
3. Custom React hook pattern (clean, reusable, maintainable)

**Decision:** Created `useTableFiltering` custom hook

**Rationale:**
- **Reusability:** Single source of truth for filtering logic
- **Type Safety:** Generic TypeScript implementation
- **Maintainability:** Changes to filtering logic only need to be made once
- **Performance:** Uses useMemo for efficient filtering
- **Flexibility:** Supports custom filter functions for complex logic

**Implementation:**
```typescript
const { filteredData, setSearchQuery, handleFilterChange } = useTableFiltering({
  data: originalData,
  searchFields: ['name', 'email'],
  filterFn: (item, filters) => /* custom logic */
});
```

**Trade-offs:**
- Slightly more code per screen (hook usage)
- Better: Clean architecture, easy to test, maintainable

---



### Decision 2: Checkpoint & Strategy Pivot (22:27 GMT+2)

**Problem:** Automated script approaches for adding search/filtering are causing JSX structure issues and TypeScript errors.

**Attempted Approaches:**
1. Sed-based text replacement - Broke JSX structure
2. Node.js code injection - Misplaced code blocks
3. Multi-edit with complex replacements - Created unclosed tags

**Decision:** Save current stable checkpoint and pivot to manual, quality-focused implementation.

**Rationale:**
- Current state: All 10 CRUD screens working, auth complete, LLM config complete
- Quality over speed: Better to have clean, working code than broken automated additions
- User is sleeping: Can save checkpoint now and continue with better approach

**New Strategy:**
1. Save checkpoint with current stable state
2. Create ONE perfect reference implementation (Users with search)
3. Document the pattern clearly
4. Manually replicate to 2-3 more screens as examples
5. Provide clear guide for remaining screens

**Trade-offs:**
- Slower: Manual implementation takes longer
- Better: Clean, maintainable, debuggable code
- Sustainable: Easy for other developers to understand and replicate

---



## Phase 2: Dashboard Visualization Enhancement (22:28 GMT+2)

### Decision 3: Chart Library Selection

**Requirement:** Add visual analytics to the dashboard for workflow executions, LLM usage, and platform health.

**Options Considered:**
1. **Chart.js** - Popular, feature-rich, large bundle size (~200KB)
2. **Recharts** - React-native, composable, good TypeScript support (~100KB)
3. **Victory** - Flexible, animation-heavy, complex API
4. **Tremor** - Tailwind-based, simple, limited customization

**Decision:** Use **Recharts**

**Rationale:**
- **React-Native:** Built for React, uses React components
- **TypeScript Support:** Excellent type definitions
- **Composable:** Easy to customize and combine charts
- **Reasonable Size:** ~100KB is acceptable for admin portal
- **Tailwind Compatible:** Works well with our design system
- **Active Maintenance:** Regular updates, good community

**Implementation Plan:**
1. Install recharts
2. Create reusable chart components
3. Add to dashboard: Line chart (LLM usage over time), Bar chart (workflow executions), Pie chart (provider distribution)
4. Ensure responsive design

---


## Decision 4: Pagination Strategy

**Requirement:** Add pagination to all data tables to handle large datasets efficiently.

**Options Considered:**
1. **Client-side pagination** - Simple, no backend changes, all data loaded at once
2. **Server-side pagination** - Efficient, scalable, requires backend API support
3. **Infinite scroll** - Modern UX, complex state management
4. **Cursor-based pagination** - Best for real-time data, complex implementation

**Decision:** Implement **hybrid approach**
- **Client-side pagination** for now (backend APIs don't support pagination yet)
- **Architecture ready for server-side** when backend adds pagination support
- Use shadcn/ui Pagination component for consistency

**Rationale:**
- Backend APIs currently return full datasets without pagination parameters
- Client-side pagination provides immediate value without backend changes
- Component design allows easy migration to server-side later
- Typical admin portal datasets are manageable on client side
- Maintains performance with reasonable page sizes (10-50 items)

**Implementation:**
- Create reusable `usePagination` hook
- Add Pagination component to all table views
- Default page size: 10 items
- Allow user to change page size (10, 25, 50, 100)
- Show total count and current range

**Future Migration Path:**
When backend adds pagination:
1. Update API client to accept `page` and `pageSize` parameters
2. Modify `usePagination` hook to trigger API calls on page change
3. Update loading states to show during pagination
4. No UI changes needed - seamless upgrade

---


## Phase 2 Complete: Dashboard Visualization & Pagination (22:35 GMT+2)

**Completed Work:**
1. ✅ Installed Recharts library (~100KB)
2. ✅ Created 3 reusable chart components (LineChart, BarChart, PieChart)
3. ✅ Added visual analytics to dashboard:
   - Bar chart: Workflow execution trends (completed/failed/running)
   - Line chart: LLM token usage over time
   - Pie chart: Provider distribution
4. ✅ Created `usePagination` hook for client-side pagination
5. ✅ Created `TablePagination` component with page controls and size selector
6. ✅ Added pagination to all 10 CRUD screens

**Results:**
- Dashboard now has professional data visualization
- All tables support pagination (10/25/50/100 items per page)
- Smart page number display with ellipsis
- Shows "X to Y of Z results"
- Zero TypeScript errors

**Architecture Notes:**
- Charts use mock data currently (ready for real API integration)
- Pagination is client-side but architected for easy server-side migration
- All components follow healthcare design theme (blue/indigo palette)

---

## Phase 3: Search & Filtering Enhancement (22:35 GMT+2)

### Decision 5: Search/Filter Implementation Strategy

**Requirement:** Add search and filtering capabilities to all data tables to help users find specific records quickly.

**Options Considered:**
1. **Global search only** - Simple, but limited functionality
2. **Column-specific filters** - Powerful, but complex UI
3. **Combined search + status filters** - Balanced approach
4. **Advanced filter builder** - Overkill for admin portal

**Decision:** Implement **combined search + contextual filters**
- Global search across multiple fields
- Status/type filters where relevant (Active/Inactive, Provider types, etc.)
- Debounced search for performance
- Filter state persists during pagination

**Rationale:**
- Users need to quickly find specific records by name, email, etc.
- Status filters are common use case (show only active users, etc.)
- Debouncing prevents excessive re-renders during typing
- Works seamlessly with existing pagination
- Maintains good UX without overwhelming interface

**Implementation Plan:**
1. Create `SearchBar` component with debounced input
2. Add filter dropdowns for status/type fields
3. Integrate with pagination (search/filter then paginate)
4. Add to each CRUD screen with appropriate search fields
5. Show result count after filtering

**Search Fields by Screen:**
- Users: username, email, fullName
- Facilities: name, location, contactEmail
- Roles: name, description
- API Definitions: name, endpoint
- Integration Profiles: name, description
- Prompts: name, description, category
- Tools: name, description
- Workflows: name, description
- Workflow Assignments: workflowName, userName
- Audit Logs: actionType, entityType, userName

---

