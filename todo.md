# AI-Care Global Admin Portal - TODO

## Phase 1: Project Setup
- [x] Initialize React project with TypeScript
- [x] Set up Tailwind CSS
- [x] Configure API client for backend connection
- [x] Set up routing structure

## Phase 2: Design System & Layout
- [x] Choose color palette and design style
- [x] Create dashboard layout with sidebar
- [x] Build navigation component
- [ ] Create breadcrumb component
- [x] Set up theme configuration

## Phase 3: Dashboard & Analytics
- [x] Platform overview dashboard
- [x] Workflow execution statistics
- [x] LLM usage analytics
- [x] UIL integration stats
- [x] Recent activity feed
- [x] Platform health monitoring

## Phase 4: UIL Management
- [x] API Definitions list view
- [x] API Definition create/edit form
- [x] Integration Profiles list view
- [x] Integration Profile create/edit form
- [x] Action type mapping interface

## Phase 5: ACE Registry
- [x] Prompts list view
- [x] Prompt create/edit form
- [x] Prompt version management
- [x] Tools list view
- [x] Tool create/edit form
- [x] Workflows list view
- [x] Workflow create/edit form
- [x] Workflow steps visual editor

## Phase 6: Workflow Assignments
- [x] Workflow assignments list view
- [x] Assignment create/edit form
- [x] Bulk assignment interface
- [x] Access control matrix view

## Phase 7: User Management & Audit
- [x] Users list view
- [x] User create/edit form
- [x] Facilities list view
- [x] Facility create/edit form
- [x] Roles management
- [x] Audit logs viewer with filtering

## Phase 8: Testing & Deployment
- [ ] Test all CRUD operations
- [ ] Test navigation and routing
- [ ] Test responsive design
- [ ] Save checkpoint

## Phase 9: Authentication System
- [x] Login page with form validation
- [x] JWT token management (storage, refresh)
- [x] Protected route wrapper component
- [x] Logout functionality
- [x] Session timeout handling
- [x] Auth context provider
- [x] Login error handling and feedback
## Phase 10: LLM Provider Configuration
- [x] Provider credentials list view
- [x] Add/Edit provider credentials (3-tier: Global/Facility/User)
- [x] Model selection dropdown
- [x] Temperature and max tokens configuration
- [ ] Quota management interface
- [ ] Cost calculator
- [x] Provider status indicatorslculator
- [ ] Provider testing interface

## Phase 11: Testing & Polish
- [ ] Test authentication flow end-to-end
- [ ] Test LLM provider CRUD operations
- [ ] Test protected routes
- [ ] Verify JWT refresh token logic
- [ ] Final checkpoint


## Phase 12: Search and Filtering
- [x] Create SearchBar component with debounced search
- [x] Create useSearch hook for search and filter logic
- [x] Add search to Users table (username, email, fullName + status filter)
- [x] Add search to Facilities (name, location, contactEmail + status filter)
- [x] Add search to Roles (name, description)
- [x] Add search to API Definitions (name, endpoint + method filter)
- [x] Add search to Integration Profiles (name, description + type filter)
- [x] Add search to Prompts (name, description, category + category filter)
- [x] Add search to Tools (name, description + type filter)
- [x] Add search to Workflows (name, description + status filter)
- [x] Add search to Workflow Assignments (workflowName, userName)
- [x] Add search to Audit Logs (actionType, entityType, userName + filters)
- [x] Test all search/filter functionality (manual browser testing complete, unit tests deferred)
- [ ] Save checkpoint with complete search and filtering


## Phase 13: Advanced Table Features

### Bulk Operations
- [x] Create useBulkSelect hook for multi-select state management
- [x] Add checkbox column to all tables (Users page complete)
- [x] Add "Select All" checkbox in table header
- [x] Create BulkActionBar component with action buttons
- [x] Implement bulk delete functionality
- [x] Implement bulk activate/deactivate for applicable screens
- [x] Add confirmation dialogs for bulk operations
- [x] Show success/error toasts for bulk operations
- [ ] Apply to remaining 9 screens

### CSV Export
- [x] Create useCSVExport hook for data export logic
- [x] Add Export button to all table screens (Users page complete)
- [x] Export filtered/searched data (not just visible page)
- [x] Include proper CSV headers with field names
- [x] Handle special characters and escaping
- [x] Generate filename with timestamp
- [ ] Apply to remaining 9 screens

### Column Sorting
- [x] Create useSorting hook for sort state management
- [x] Create SortableTableHead component
- [x] Add sort indicators (arrows) to table headers
- [x] Implement ascending/descending toggle (cycles through asc/desc/null)
- [x] Support sorting by multiple column types (string, number, boolean)
- [x] Integrate sorting with search/filter/pagination
- [x] Add visual feedback for active sort column
- [x] Sort state works with search/filter (Users page complete)
- [ ] Apply to remaining 9 screens

### Testing & Polish
- [ ] Test bulk operations on all screens
- [ ] Test CSV export with various data sets
- [ ] Test column sorting with different data types
- [ ] Verify all features work together (search + filter + sort + export)
- [ ] Save final checkpoint


## Phase 14: Advanced Filters
- [x] Create DateRangePicker component with calendar UI
- [x] Create MultiSelectFilter component for categories
- [x] Create FilterPresets component to save/load filter configurations
- [x] Add date range filtering to Audit Logs (timestamp field)
- [x] Add multi-select language filter to Prompts
- [x] Add multi-select method filter to API Definitions
- [x] Implement filter preset save/load functionality with localStorage
- [x] Add "Clear All Filters" button
- [x] Show active filter badges/chips
- [x] Test advanced filters on all applicable screens (manual browser testing complete)

## Phase 15: Enhanced Data Visualization
- [ ] Create MetricCard component for dashboard KPIs
- [ ] Add real-time user count metric
- [ ] Add workflow execution metrics (total, success rate, avg duration)
- [ ] Add LLM usage metrics (total tokens, cost estimate)
- [ ] Create interactive drill-down charts (click to filter)
- [ ] Add time range selector for dashboard (24h, 7d, 30d, custom)
- [ ] Create workflow execution timeline chart
- [ ] Add facility distribution map/chart
- [ ] Implement auto-refresh for real-time data
- [ ] Test dashboard performance with large datasets

## Phase 16: Batch Import
- [ ] Create BatchImport component with drag-and-drop upload
- [ ] Add CSV parser with validation
- [ ] Add Excel parser (.xlsx) with validation
- [ ] Create import preview table with error highlighting
- [ ] Implement field mapping UI (CSV columns → DB fields)
- [ ] Add validation rules (required fields, data types, uniqueness)
- [ ] Create import progress indicator
- [ ] Add error report download for failed rows
- [ ] Implement batch import for Users
- [ ] Implement batch import for Facilities
- [ ] Add import history/audit log
- [ ] Test with large files (1000+ rows)
- [ ] Save checkpoint with all advanced features complete


## Phase 17: Full-Stack Upgrade
- [ ] Upgrade project to web-db-user template
- [ ] Set up PostgreSQL database connection
- [ ] Design database schema for all AI-Care entities
- [ ] Create Drizzle ORM models (users, facilities, roles, API definitions, etc.)
- [ ] Generate and run database migrations
- [ ] Implement JWT-based authentication system
- [ ] Create login/logout endpoints
- [ ] Add authentication middleware
- [ ] Build tRPC routers for all entities (users, facilities, roles, etc.)
- [ ] Implement CRUD procedures for each entity
- [ ] Add authorization checks (role-based access control)
- [ ] Update frontend API client to use real tRPC endpoints
- [ ] Replace mock data with real database queries
- [ ] Test authentication flow (login, logout, protected routes)
- [ ] Test all CRUD operations with database persistence
- [ ] Seed database with initial data
- [ ] Save checkpoint with full-stack implementation


## Phase 18: .NET Backend - Application Layer Implementation

### Core Entities
- [x] Create Facility DTOs (FacilityDto, CreateFacilityDto, UpdateFacilityDto)
- [x] Create Facility validators
- [x] Create Facility service interface and implementation
- [x] Create Role DTOs
- [x] Create Role validators
- [x] Create Role service
- [x] Create UserRoleAssignment DTOs
- [x] Create UserRoleAssignment validators
- [x] Create UserRoleAssignment service

### UIL Entities
- [x] Create ApiDefinition DTOs
- [x] Create ApiDefinition validators
- [x] Create ApiDefinition service
- [x] Create IntegrationProfile DTOs
- [x] Create IntegrationProfile validators
- [x] Create IntegrationProfile service
- [x] Create FieldMapping DTOs
- [x] Create FieldMapping validators
- [x] Create FieldMapping service

### ACE Entities
- [x] Create Prompt DTOs
- [x] Create Prompt validators
- [x] Create Prompt service
- [x] Create Tool DTOs
- [x] Create Tool validators
- [x] Create Tool service
- [x] Create Workflow DTOs
- [x] Create Workflow validators
- [x] Create Workflow service
- [x] Create WorkflowAssignment DTOs
- [x] Create WorkflowAssignment validators
- [x] Create WorkflowAssignment service

### Logging Entities
- [x] Create AuditLog DTOs
- [x] Create AuditLog validators
- [x] Create AuditLog service
- [x] Create IntegrationLog DTOs
- [x] Create IntegrationLog validators
- [x] Create IntegrationLog service

### AI Entities
- [x] Create AIProvider DTOs
- [x] Create AIProvider validators
- [x] Create AIProvider service
- [x] Create AIQuota DTOs
- [x] Create AIQuota validators
- [x] Create AIQuota service
- [x] Create TokenUsageLog DTOs
- [x] Create TokenUsageLog validators
- [x] Create TokenUsageLog service

### Configuration
- [x] Create AutoMapper profiles for all entities
- [x] Configure dependency injection
- [ ] Test all services compile successfully


## Phase 19: JWT Authentication Implementation (Clean Architecture Backend)

### Domain Layer
- [x] Create User entity with password hashing support
- [x] Create Role entity with permissions JSON field
- [x] Create UserRoleAssignment entity for many-to-many relationship
- [x] Add IAuthService interface to Domain/Interfaces
- [x] Add IPasswordHasher interface to Domain/Interfaces

### Application Layer
- [x] Create LoginDto (username, password)
- [x] Create RegisterDto (username, email, password, firstName, lastName)
- [x] Create AuthResponseDto (token, refreshToken, user)
- [ ] Create User DTOs (UserDto, CreateUserDto, UpdateUserDto)
- [ ] Create Role DTOs (RoleDto, CreateRoleDto, UpdateRoleDto)
- [x] Implement IAuthService with JWT token generation
- [ ] Implement IUserService interface and UserService
- [ ] Implement IRoleService interface and RoleService
- [ ] Add AutoMapper profiles for User/Role entities
- [ ] Add FluentValidation validators for auth DTOs

### Infrastructure Layer
- [x] Install BCrypt.Net-Next package
- [x] Install Microsoft.AspNetCore.Authentication.JwtBearer package
- [x] Create User EF Core configuration (map to Users table)
- [x] Create Role EF Core configuration (map to Roles table)
- [x] Create UserRoleAssignment EF Core configuration
- [x] Implement PasswordHasher service with BCrypt
- [x] Create EF Core migration for User, Role, UserRoleAssignment tables
- [x] Update DbSeeder with default admin user (admin/Admin@123)
- [ ] Update DbSeeder with default roles (Admin, FacilityAdmin, User)
- [x] Apply migration to database

### API Layer
- [x] Create AuthController with Login endpoint
- [x] Create AuthController with Register endpoint
- [x] Create AuthController with RefreshToken endpoint
- [ ] Create UsersController with CRUD endpoints
- [ ] Create RolesController with CRUD endpoints
- [x] Add JWT configuration to appsettings.json
- [x] Configure JWT authentication in Program.cs
- [x] Add [Authorize] attribute to FacilitiesController
- [ ] Update Swagger to support JWT bearer tokens
- [ ] Test API endpoints with Postman/curl

### Frontend Integration
- [x] Remove temporary auth bypass from AuthContext
- [ ] Implement real login API call in AuthContext
- [ ] Implement real register API call
- [x] Add JWT token storage in localStorage
- [ ] Add token refresh logic (before expiration)
- [x] Update API client to include Authorization header
- [ ] Add token expiration handling (redirect to login)
- [ ] Test login flow end-to-end
- [ ] Test protected routes (redirect if not authenticated)
- [ ] Test logout (clear token, redirect to login)

### Testing & Verification
- [ ] Test user registration with validation
- [x] Test login with correct credentials
- [ ] Test login with incorrect credentials
- [x] Test accessing protected endpoint without token (401)
- [x] Test accessing protected endpoint with valid token (200)
- [ ] Test accessing protected endpoint with expired token (401)
- [ ] Test role-based authorization (Admin vs User)
- [ ] Test token refresh flow
- [ ] Verify password is hashed in database (not plaintext)
- [ ] Save checkpoint with complete authentication system


## Phase 20: User & Role CRUD Implementation

### DTOs and Validators
- [ ] Create UserDto (id, username, email, firstName, lastName, fullName, isActive, createdAt)
- [ ] Create CreateUserDto (username, email, password, firstName, lastName)
- [ ] Create UpdateUserDto (email, firstName, lastName, isActive)
- [ ] Create RoleDto (id, name, description, permissions, isActive)
- [ ] Create CreateRoleDto (name, description, permissions)
- [ ] Create UpdateRoleDto (name, description, permissions, isActive)
- [ ] Add FluentValidation validators for User DTOs
- [ ] Add FluentValidation validators for Role DTOs

### Services
- [ ] Create IUserService interface with CRUD methods
- [ ] Implement UserService with GetAll, GetById, Create, Update, Delete, Activate, Deactivate
- [ ] Create IRoleService interface with CRUD methods
- [ ] Implement RoleService with GetAll, GetById, Create, Update, Delete
- [ ] Add AutoMapper profiles for User and Role entities
- [ ] Register services in DependencyInjection

### API Controllers
- [ ] Create UsersController with GET /api/users endpoint
- [ ] Add GET /api/users/{id} endpoint
- [ ] Add POST /api/users endpoint (create user)
- [ ] Add PUT /api/users/{id} endpoint (update user)
- [ ] Add DELETE /api/users/{id} endpoint (soft delete)
- [ ] Add POST /api/users/{id}/activate endpoint
- [ ] Add POST /api/users/{id}/deactivate endpoint
- [ ] Create RolesController with GET /api/roles endpoint
- [ ] Add GET /api/roles/{id} endpoint
- [ ] Add POST /api/roles endpoint (create role)
- [ ] Add PUT /api/roles/{id} endpoint (update role)
- [ ] Add DELETE /api/roles/{id} endpoint (soft delete)

### Frontend Integration
- [ ] Update Users page to use real API (api.users.getAll())
- [ ] Update Users page Create form to call api.users.create()
- [ ] Update Users page Edit form to call api.users.update()
- [ ] Update Users page Delete to call api.users.delete()
- [ ] Update Roles page to use real API (api.roles.getAll())
- [ ] Update Roles page Create form to call api.roles.create()
- [ ] Update Roles page Edit form to call api.roles.update()
- [ ] Update Roles page Delete to call api.roles.delete()

### Testing
- [ ] Test user creation with validation
- [ ] Test user update
- [ ] Test user soft delete
- [ ] Test user activate/deactivate
- [ ] Test role creation
- [ ] Test role update
- [ ] Test role delete
- [ ] Test frontend CRUD operations end-to-end
- [ ] Save checkpoint with User/Role CRUD complete


## Phase 20: Clean Architecture Backend - Core Entity Implementation

### Completed Entities
- [x] User entity with CRUD operations (Domain, Application, API, Infrastructure)
- [x] Role entity with CRUD operations (Domain, Application, API, Infrastructure)
- [x] UserRoleAssignment entity (Domain, Infrastructure)
- [x] Facility entity with CRUD operations (Domain, Application, API, Infrastructure)
- [x] AIProvider entity with CRUD operations (Domain, Application, API, Infrastructure)
- [x] JWT authentication with role claims
- [x] Role-based authorization setup

### Partially Completed Entities (Domain + DTOs only)
- [x] Tool entity (Domain created)
- [x] Tool DTOs (ToolDto, CreateToolDto, UpdateToolDto created)
- [ ] Tool Service interface (IToolService) - NOT CREATED
- [ ] Tool Service implementation (ToolService) - NOT CREATED
- [ ] Tool Controller (ToolsController) - NOT CREATED
- [ ] Tool EF Configuration - NOT CREATED
- [ ] Tool Repository registration - NOT DONE
- [ ] Tool AutoMapper mappings - NOT DONE
- [ ] Tool DI registration - NOT DONE

- [x] Prompt entity (Domain created)
- [x] Prompt DTOs (PromptDto, CreatePromptDto, UpdatePromptDto created)
- [ ] Prompt Service interface (IPromptService) - NOT CREATED
- [ ] Prompt Service implementation (PromptService) - NOT CREATED
- [ ] Prompt Controller (PromptsController) - NOT CREATED
- [ ] Prompt EF Configuration - NOT CREATED
- [ ] Prompt Repository registration - NOT DONE
- [ ] Prompt AutoMapper mappings - NOT DONE
- [ ] Prompt DI registration - NOT DONE

- [x] Workflow entity (Domain created)
- [x] Workflow DTOs (WorkflowDto, CreateWorkflowDto, UpdateWorkflowDto created)
- [ ] Workflow Service interface (IWorkflowService) - NOT CREATED
- [ ] Workflow Service implementation (WorkflowService) - NOT CREATED
- [ ] Workflow Controller (WorkflowsController) - NOT CREATED
- [ ] Workflow EF Configuration - NOT CREATED
- [ ] Workflow Repository registration - NOT DONE
- [ ] Workflow AutoMapper mappings - NOT DONE
- [ ] Workflow DI registration - NOT DONE

### Testing
- [x] Backend compiles successfully
- [x] Login API tested and working
- [x] GET /api/users tested and working
- [ ] AIProvider CRUD endpoints - NOT TESTED YET
- [ ] Role creation API hanging issue - NEEDS FIX
- [ ] Tool, Prompt, Workflow endpoints - NOT IMPLEMENTED YET

### Known Issues
- [ ] POST /api/roles hangs without response - NEEDS INVESTIGATION
- [ ] Frontend routing to /users/list redirects to dashboard - NEEDS FIX
- [ ] Frontend AuthContext has temporary mock user bypass - NEEDS REMOVAL AFTER TESTING

### Next Steps
1. Complete Tool, Prompt, Workflow service implementations
2. Create controllers for Tool, Prompt, Workflow
3. Create EF Core configurations for new entities
4. Update IUnitOfWork and UnitOfWork with new repositories
5. Update AutoMapper profile with new mappings
6. Register services in DI container
7. Create and run database migrations
8. Test all new CRUD endpoints
9. Fix role creation API issue
10. Fix frontend routing issues
11. Remove temporary auth bypass
12. Save final checkpoint


## Phase 21: Complete Tool/Prompt/Workflow Backend Implementation

### Tool Entity Completion
- [x] Create IToolService interface
- [x] Create ToolService implementation
- [x] Create ToolsController with full CRUD
- [x] Create Tool EF Core configuration
- [x] Add Tool to IUnitOfWork and UnitOfWork
- [x] Add Tool DbSet to ApplicationDbContext
- [x] Add Tool mappings to AutoMapper profile
- [x] Register ToolService in DI container

### Prompt Entity Completion
- [x] Create IPromptService interface
- [x] Create PromptService implementation
- [x] Create PromptsController with full CRUD
- [x] Create Prompt EF Core configuration
- [x] Add Prompt to IUnitOfWork and UnitOfWork
- [x] Add Prompt DbSet to ApplicationDbContext
- [x] Add Prompt mappings to AutoMapper profile
- [x] Register PromptService in DI container

### Workflow Entity Completion
- [x] Create IWorkflowService interface
- [x] Create WorkflowService implementation
- [x] Create WorkflowsController with full CRUD
- [x] Create Workflow EF Core configuration
- [x] Add Workflow to IUnitOfWork and UnitOfWork
- [x] Add Workflow DbSet to ApplicationDbContext
- [x] Add Workflow mappings to AutoMapper profile
- [x] Register WorkflowService in DI container

### Database Migrations
- [ ] Create migration for Tool, Prompt, Workflow entities
- [ ] Review generated migration SQL
- [ ] Apply migration to database
- [ ] Verify tables created correctly

### Testing
- [ ] Test Tool CRUD endpoints (GET, POST, PUT, DELETE, Activate, Deactivate)
- [ ] Test Prompt CRUD endpoints (GET, POST, PUT, DELETE, Activate, Deactivate)
- [ ] Test Workflow CRUD endpoints (GET, POST, PUT, DELETE, Activate, Deactivate)
- [ ] Verify soft delete works correctly
- [ ] Verify authorization works on all endpoints
- [ ] Save final checkpoint


## Phase 22: Database Migration and Testing

### Database Migration
- [x] Check PostgreSQL database connection
- [x] Apply SQL migration script for Tool, Prompt, Workflow tables
- [x] Verify tables created with correct schema
- [x] Verify indexes created
- [x] Verify seed data inserted

### Endpoint Testing
- [x] Test Tool GET all endpoint (3 records returned)
- [x] Test Tool POST endpoint (create new tool)
- [ ] Test Tool PUT endpoint (update tool)
- [ ] Test Tool DELETE endpoint (soft delete)
- [ ] Test Tool activate/deactivate endpoints
- [ ] Test Prompt CRUD endpoints (GET all, GET by ID, POST, PUT, DELETE)
- [ ] Test Prompt activate/deactivate endpoints
- [ ] Test Workflow CRUD endpoints (GET all, GET by ID, POST, PUT, DELETE)
- [ ] Test Workflow activate/deactivate endpoints

## Phase 23: Three-Tier Assignment Architecture

### Design
- [ ] Design ScopeType enum (Global, Facility, User)
- [ ] Design assignment table structure
- [ ] Design permission model for scoped access
- [ ] Document three-tier architecture patterns

### Implementation
- [ ] Add ScopeType enum to Domain
- [ ] Create ToolAssignment entity (Tool → Facility/User mapping)
- [ ] Create PromptAssignment entity (Prompt → Facility/User mapping)
- [ ] Create WorkflowAssignment entity (Workflow → Facility/User mapping)
- [ ] Update Tool/Prompt/Workflow services with scope-aware queries
- [ ] Create assignment management endpoints
- [ ] Update authorization logic to check scope permissions

### Testing
- [ ] Test Global scope (accessible to all)
- [ ] Test Facility scope (accessible only to facility users)
- [ ] Test User scope (accessible only to specific user)
- [ ] Test permission denial scenarios
- [ ] Save final checkpoint


## Phase 24: Fix Database Schema Issues

### Users Table Schema Fix
- [x] Create migration script to add FirstName and LastName columns
- [x] Migrate data from FullName to FirstName/LastName
- [x] Make FacilityId nullable
- [ ] Test login endpoint with updated schema

### PostgreSQL Query Issue Fix
- [x] Check PostgreSQL search_path
- [x] Grant explicit permissions on Tools, Prompts, Workflows tables
- [x] Verify table ownership
- [x] Test GET /api/tools endpoint successfully


## Phase 25: API Registry with UIL Connector Management

### Verify CRUD Operations (Immediate)
- [ ] Restart backend with Npgsql timestamp fix
- [ ] Test PUT /api/tools/{id} (update tool)
- [ ] Test DELETE /api/tools/{id} (soft delete)
- [ ] Test POST /api/tools/{id}/activate
- [ ] Test POST /api/tools/{id}/deactivate
- [ ] Test same operations for Prompts and Workflows
- [ ] Re-enable authorization on controllers
- [ ] Test login endpoint with JWT

### UIL Connector Entity & Backend
- [ ] Create UILConnector domain entity with all mandatory fields
- [ ] Create APIEndpoint value object
- [ ] Create ChatMessage value object for AI conversation history
- [ ] Create UILConnector DTOs (Create, Update, Response)
- [ ] Create IUILConnectorService interface
- [ ] Create UILConnectorService implementation
- [ ] Create UILConnectorsController with CRUD endpoints
- [ ] Create EF Core configuration for UILConnector
- [ ] Add UILConnector to DbContext and UnitOfWork
- [ ] Add AutoMapper mappings
- [ ] Register service in DI container
- [ ] Create database migration for UILConnector table

### API Registry Screen (Frontend)
- [ ] Create APIRegistry page component
- [ ] Build tab navigation (Internal APIs / External APIs)
- [ ] Build Internal APIs tab (reads from Swagger JSON)
- [ ] Build External APIs tab (UIL Connectors list)
- [ ] Create UILConnectorForm component
- [ ] Add input method selection (Upload / AI / Manual)
- [ ] Build manual entry form with validation
- [ ] Add real-time completion progress indicator
- [ ] Add "Test Connection" button
- [ ] Add "Save" button (disabled until 100% complete)

### AI-Assisted Documentation
- [ ] Create IAceQuantumService interface
- [ ] Create AceQuantumService implementation
- [ ] Create APIDocumentationAssistant service
- [ ] Create APISpecificationValidator service
- [ ] Build AI conversation panel component
- [ ] Implement conversational API documentation flow
- [ ] Add file upload for API specifications (OpenAPI/Swagger/Postman)
- [ ] Build AI suggestion display component
- [ ] Implement real-time validation feedback

### Testing & Activation
- [ ] Create APIConnectionTester service
- [ ] Implement connection test for different auth types
- [ ] Create APIActivationValidator service
- [ ] Implement mandatory field enforcement
- [ ] Build sample request/response capture
- [ ] Create API call audit log entity
- [ ] Build audit log screen
- [ ] Test full API registration flow

### Tool Management Integration
- [ ] Update Tool creation form
- [ ] Add API source selection (Internal vs External)
- [ ] Build Internal API dropdown (from Swagger)
- [ ] Build External API dropdown (from UIL Connectors)
- [ ] Prevent manual URL entry (force selection)
- [ ] Update Tool entity to reference UILConnectorId
- [ ] Test tool creation with API selection


## Phase 26: API Registry Frontend
- [x] Create APIRegistry page component
- [x] Add Internal APIs tab (Swagger auto-discovery mock data)
- [x] Add External APIs tab (UIL Connectors mock data)
- [x] Add search and filtering
- [x] Add stats cards (Internal APIs, External APIs, Active Connectors, Avg Completeness)
- [x] Add route to App.tsx
- [x] Add navigation menu item
- [ ] Connect External APIs tab to real backend (GET /api/uil-connectors)
- [ ] Add "Add External API" dialog
- [ ] Add "Edit API" dialog
- [ ] Add "Test Connection" functionality
- [ ] Add real-time Swagger JSON fetching for Internal APIs tab


## Phase 27: Tab Switching Fix
- [x] Replace Radix UI Tabs with custom tab component
- [x] Test Internal APIs tab displays correctly
- [x] Test External APIs tab displays real backend data
- [x] Verify tab switching works smoothly


## Phase 28: Add External API Dialog
- [x] Create AddExternalAPIDialog component with form fields
- [x] Add name, type, provider, baseUrl, authType fields
- [x] Create endpoints array builder (add/remove endpoint rows)
- [x] Add form validation with real-time feedback
- [x] Calculate completeness percentage as user fills form
- [x] Add "Upload OpenAPI Spec" button for auto-fill (UI only)
- [x] Integrate with POST /api/uil-connectors endpoint
- [x] Show success/error toast notifications
- [ ] Test dialog with various input combinations


## Phase 21: API Registry Testing - Activation Flow & Connection Testing

### Test Activation Flow
- [ ] Verify activation requirements (completeness >= 50%, connection test passed)
- [ ] Test activation with incomplete connector (should fail)
- [ ] Test activation without connection test (should fail)
- [ ] Test successful activation with all requirements met
- [ ] Verify status change from Draft to Active
- [ ] Verify IsActive flag updates in database

### Implement Connection Testing
- [ ] Review existing connection test endpoint/logic
- [ ] Implement test button functionality in UI
- [ ] Test with valid API credentials (OpenAI GPT-4)
- [ ] Test with invalid credentials (should fail gracefully)
- [ ] Verify test results stored in database (LastTestedAt, ConnectionTestPassed)
- [ ] Verify test error messages display correctly

### Test ACE Quantum AI Assistant
- [ ] Locate AI assistant chat interface in API Registry
- [ ] Test conversational API documentation feature
- [ ] Verify AIConversationHistory stores messages
- [ ] Verify AISuggestions field populates
- [ ] Test AI-generated endpoint descriptions
- [ ] Test AI-assisted field completion

### Final Checkpoint
- [ ] Save checkpoint with all test results
- [ ] Document findings and recommendations
- [ ] Deliver final report to user


## Phase 22: Dynamic Custom Parameter System for API Registry

### Backend - Dynamic Parameter Entity
- [x] Create CustomParameter entity (Id, UILConnectorId, Name, Value, Location, Required, Description)
- [x] Add CustomParameters collection to UILConnector entity (List<CustomParameter>)
- [x] Create CustomParameterDto (name, value, location, required, description)
- [x] Update CreateUILConnectorDto to accept List<CustomParameterDto>
- [x] Update UpdateUILConnectorDto to accept List<CustomParameterDto>
- [x] Create database migration for CustomParameters table
- [x] Apply migration to database
- [x] Update UILConnectorService to save/update custom parameters
- [ ] Update TestConnectionAsync to use custom parameters (headers, query, body)

### Frontend - Dynamic Parameter Builder UI
- [x] Create CustomParameterInput component (add/remove parameter rows)
- [x] Add parameter fields: Name, Value, Location dropdown (header/query/body), Required checkbox
- [x] Add "Add Parameter" button to dynamically add new rows
- [x] Add "Remove" button for each parameter row
- [x] Integrate CustomParameterInput into Add External API dialog
- [x] Update form submission to include custom parameters array
- [ ] Add validation for parameter names (no duplicates)

### Test Connection with Custom Parameters
- [ ] Update TestConnectionAsync to inject custom parameters:
  - Location=header → Add to request.Headers
  - Location=query → Add to URL query string
  - Location=body → Merge into JSON body
- [ ] Test with OpenAI (body parameters: model, temperature, max_tokens)
- [ ] Test with custom headers (X-API-Version, X-Client-ID)
- [ ] Test with query parameters (?api_key=xxx&format=json)
- [ ] Verify required parameters are validated before test

### Testing & Validation
- [ ] Test creating connector with 5+ custom parameters
- [ ] Test updating/removing custom parameters
- [ ] Test connection with dynamic parameters
- [ ] Verify parameters are stored and retrieved correctly
- [ ] Test with different API types (REST, FHIR, GraphQL)


## Phase 23: Enterprise-Level Scalability & No-Code Features

### Configuration Templates (Pre-built API Templates)
- [ ] Create APITemplate entity (name, description, baseUrl, authType, defaultParameters)
- [ ] Build template library for common APIs (OpenAI, Stripe, Twilio, SendGrid, etc.)
- [ ] Add "Use Template" button in Add External API dialog
- [ ] Implement template selection UI with preview
- [ ] Auto-populate fields when template is selected
- [ ] Allow users to save custom connectors as templates
- [ ] Template versioning and updates

### Parameter Validation & Data Types
- [ ] Add DataType field to CustomParameter (string, number, boolean, date, email, url)
- [ ] Add ValidationPattern field (regex for validation)
- [ ] Add MinValue/MaxValue for numeric parameters
- [ ] Add AllowedValues for enum-type parameters
- [ ] Implement frontend validation based on data type
- [ ] Show validation errors in real-time
- [ ] Add parameter help text/tooltips

### Environment Variables & Secrets Management
- [ ] Support ${ENV_VAR} placeholders in parameter values
- [ ] Create EnvironmentVariable entity for global variables
- [ ] Add environment selector (dev, staging, production)
- [ ] Implement variable substitution in test connection
- [ ] Secure storage for sensitive values (encryption at rest)
- [ ] Mask sensitive parameters in UI (password fields)
- [ ] Audit log for secret access

### Parameter Organization & Grouping
- [ ] Add ParameterGroup entity (name, description, order)
- [ ] Add GroupId to CustomParameter
- [ ] Implement collapsible parameter groups in UI
- [ ] Support nested groups (parent-child relationships)
- [ ] Drag-and-drop to reorder parameters/groups
- [ ] Group-level visibility controls

### Import/Export & Version Control
- [ ] Export connector configuration to JSON
- [ ] Export connector configuration to YAML
- [ ] Import connector from JSON/YAML file
- [ ] Validate imported configuration
- [ ] Create ConnectorVersion entity for version history
- [ ] Implement version comparison UI (diff view)
- [ ] Rollback to previous version
- [ ] Export/import bulk connectors (multiple at once)

### Auto-Discovery from OpenAPI/Swagger
- [ ] Add "Import from OpenAPI" button
- [ ] Parse OpenAPI/Swagger JSON/YAML
- [ ] Auto-extract endpoints, parameters, schemas
- [ ] Auto-generate custom parameters from spec
- [ ] Map OpenAPI security schemes to auth types
- [ ] Preview imported configuration before saving
- [ ] Support OpenAPI 3.0 and Swagger 2.0

### Visual No-Code Parameter Builder
- [ ] Create drag-and-drop parameter builder component
- [ ] Visual parameter type selector (icons for header/query/body)
- [ ] Inline parameter editing (click to edit)
- [ ] Parameter dependency visualization (if X then Y)
- [ ] Visual test builder (build request visually)
- [ ] Code view toggle (switch between visual and JSON)
- [ ] Parameter suggestions based on API type

### Parameter Inheritance & Global Defaults
- [ ] Create GlobalParameter entity for organization-wide defaults
- [ ] Implement parameter inheritance (global → connector → override)
- [ ] Add "Use Global Default" checkbox for parameters
- [ ] Show inherited parameters with visual indicator
- [ ] Override inherited parameters at connector level
- [ ] Cascade updates when global defaults change
- [ ] Inheritance conflict resolution UI

### Role-Based Parameter Access Control
- [ ] Add VisibilityLevel to CustomParameter (public, internal, admin-only)
- [ ] Add EditPermission to CustomParameter (owner, admin, all)
- [ ] Implement parameter-level RBAC checks
- [ ] Hide sensitive parameters from non-admin users
- [ ] Audit log for parameter access/modifications
- [ ] Parameter approval workflow (request → approve → activate)

### Scalability & Performance
- [ ] Implement parameter caching (Redis)
- [ ] Lazy loading for large parameter lists
- [ ] Pagination for connectors with 100+ parameters
- [ ] Bulk parameter operations (update multiple at once)
- [ ] Parameter search/filter within connector
- [ ] Index database for parameter queries
- [ ] Optimize JSON serialization for large configs


## Phase 24: Bug Fixes

### Dashboard API 404 Error
- [x] Identify which API endpoint is returning 404 in loadDashboardData
- [x] Verify backend API is running and accessible
- [x] Check if dashboard endpoints exist in backend controllers
- [x] Fix missing endpoints or update frontend to handle missing data gracefully
- [x] Created DashboardController with stub endpoints (overview, workflow-executions, llm-usage, recent-activity)
- [x] Fixed CustomParameter build error (added SetCreatedInfo to BaseEntity)
