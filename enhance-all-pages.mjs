import fs from 'fs';

// Configuration for each page
const pageConfigs = [
  {
    file: 'client/src/pages/users/Facilities.tsx',
    searchFields: ['name', 'location', 'contactEmail'],
    searchPlaceholder: 'Search facilities by name, location, or email...',
    filters: [
      {
        key: 'status',
        label: 'Status',
        options: [
          { label: 'Active', value: 'active' },
          { label: 'Inactive', value: 'inactive' }
        ]
      }
    ]
  },
  {
    file: 'client/src/pages/users/Roles.tsx',
    searchFields: ['name', 'description'],
    searchPlaceholder: 'Search roles by name or description...',
    filters: []
  },
  {
    file: 'client/src/pages/uil/ApiDefinitions.tsx',
    searchFields: ['name', 'category', 'baseUrl'],
    searchPlaceholder: 'Search APIs by name, category, or URL...',
    filters: [
      {
        key: 'category',
        label: 'Category',
        options: [
          { label: 'EMR', value: 'emr' },
          { label: 'HIS', value: 'his' },
          { label: 'Lab', value: 'lab' },
          { label: 'Pharmacy', value: 'pharmacy' }
        ]
      },
      {
        key: 'authType',
        label: 'Auth Type',
        options: [
          { label: 'Bearer', value: 'bearer' },
          { label: 'API Key', value: 'apikey' },
          { label: 'Basic', value: 'basic' },
          { label: 'None', value: 'none' }
        ]
      }
    ]
  },
  {
    file: 'client/src/pages/uil/IntegrationProfiles.tsx',
    searchFields: ['actionType', 'dataType'],
    searchPlaceholder: 'Search profiles by action type or data type...',
    filters: []
  },
  {
    file: 'client/src/pages/ace/Prompts.tsx',
    searchFields: ['name', 'description', 'language'],
    searchPlaceholder: 'Search prompts by name, description, or language...',
    filters: [
      {
        key: 'language',
        label: 'Language',
        options: [
          { label: 'English', value: 'en' },
          { label: 'Arabic', value: 'ar' },
          { label: 'French', value: 'fr' }
        ]
      },
      {
        key: 'riskLevel',
        label: 'Risk Level',
        options: [
          { label: 'Low', value: 'low' },
          { label: 'Medium', value: 'medium' },
          { label: 'High', value: 'high' }
        ]
      }
    ]
  },
  {
    file: 'client/src/pages/ace/Tools.tsx',
    searchFields: ['name', 'description'],
    searchPlaceholder: 'Search tools by name or description...',
    filters: []
  },
  {
    file: 'client/src/pages/ace/Workflows.tsx',
    searchFields: ['name', 'code', 'description'],
    searchPlaceholder: 'Search workflows by name, code, or description...',
    filters: [
      {
        key: 'status',
        label: 'Status',
        options: [
          { label: 'Draft', value: 'draft' },
          { label: 'In Review', value: 'inreview' },
          { label: 'Active', value: 'active' },
          { label: 'Archived', value: 'archived' }
        ]
      }
    ]
  },
  {
    file: 'client/src/pages/WorkflowAssignments.tsx',
    searchFields: ['workflowGuid', 'facilityId'],
    searchPlaceholder: 'Search assignments by workflow or facility...',
    filters: [
      {
        key: 'isActive',
        label: 'Status',
        options: [
          { label: 'Active', value: 'true' },
          { label: 'Inactive', value: 'false' }
        ]
      }
    ]
  },
  {
    file: 'client/src/pages/AuditLogs.tsx',
    searchFields: ['userId', 'actionType', 'entityType'],
    searchPlaceholder: 'Search logs by user, action, or entity...',
    filters: [
      {
        key: 'actionType',
        label: 'Action Type',
        options: [
          { label: 'Create', value: 'create' },
          { label: 'Update', value: 'update' },
          { label: 'Delete', value: 'delete' },
          { label: 'View', value: 'view' }
        ]
      },
      {
        key: 'status',
        label: 'Status',
        options: [
          { label: 'Success', value: 'success' },
          { label: 'Failed', value: 'failed' }
        ]
      }
    ]
  }
];

// Function to add search/filter to a page
function enhancePage(config) {
  const filePath = `/home/ubuntu/aicare-admin-portal/${config.file}`;
  let content = fs.readFileSync(filePath, 'utf8');

  // Check if SearchFilter is already imported
  if (!content.includes('import SearchFilter')) {
    // Add SearchFilter import after other imports
    const lastImportIndex = content.lastIndexOf('import ');
    const endOfLastImport = content.indexOf(';', lastImportIndex) + 1;
    content = content.slice(0, endOfLastImport) + 
              '\nimport SearchFilter from "@/components/SearchFilter";' +
              content.slice(endOfLastImport);
  }

  // Add search state if not exists
  if (!content.includes('const [searchQuery, setSearchQuery]')) {
    // Find the line with useState declarations
    const statePattern = /const \[data, setData\] = useState.*?;/;
    const match = content.match(statePattern);
    if (match) {
      const insertPos = content.indexOf(match[0]) + match[0].length;
      content = content.slice(0, insertPos) +
                '\n  const [searchQuery, setSearchQuery] = useState("");' +
                '\n  const [filters, setFilters] = useState<Record<string, string>>({});' +
                content.slice(insertPos);
    }
  }

  // Add filter logic before return statement
  if (!content.includes('// Filter data based on search and filters')) {
    const returnPattern = /return \(/;
    const returnMatch = content.match(returnPattern);
    if (returnMatch) {
      const insertPos = content.indexOf(returnMatch[0]);
      
      // Generate filter logic based on search fields
      const searchConditions = config.searchFields.map(field => 
        `item.${field}?.toString().toLowerCase().includes(searchQuery.toLowerCase())`
      ).join(' || ');
      
      const filterLogic = `
  // Filter data based on search and filters
  const filteredData = data.filter((item) => {
    // Search filter
    const matchesSearch = !searchQuery || (${searchConditions});
    
    // Additional filters
    const matchesFilters = Object.entries(filters).every(([key, value]) => {
      if (!value) return true;
      return item[key]?.toString().toLowerCase() === value.toLowerCase();
    });
    
    return matchesSearch && matchesFilters;
  });

  `;
      
      content = content.slice(0, insertPos) + filterLogic + content.slice(insertPos);
    }
  }

  // Replace data.length with filteredData.length and data.map with filteredData.map
  content = content.replace(/\{data\.length === 0/g, '{filteredData.length === 0');
  content = content.replace(/\{data\.map\(/g, '{filteredData.map(');

  // Add SearchFilter component before the Card component
  if (!content.includes('<SearchFilter')) {
    const cardPattern = /<Card>/;
    const cardMatch = content.match(cardPattern);
    if (cardMatch) {
      const insertPos = content.indexOf(cardMatch[0]);
      
      const filterConfig = config.filters.length > 0 ? 
        `filters={${JSON.stringify(config.filters, null, 10)}}
          onFilterChange={(key, value) => setFilters(prev => ({ ...prev, [key]: value }))}` : '';
      
      const searchFilterComponent = `
        <SearchFilter
          searchPlaceholder="${config.searchPlaceholder}"
          onSearchChange={setSearchQuery}
          ${filterConfig}
        />

        `;
      
      content = content.slice(0, insertPos) + searchFilterComponent + content.slice(insertPos);
    }
  }

  fs.writeFileSync(filePath, content, 'utf8');
  console.log(`✅ Enhanced ${config.file}`);
}

// Enhance all pages
pageConfigs.forEach(config => {
  try {
    enhancePage(config);
  } catch (error) {
    console.error(`❌ Failed to enhance ${config.file}:`, error.message);
  }
});

console.log('\n✅ All pages enhanced with search and filtering!');
