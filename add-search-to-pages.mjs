import fs from 'fs';
import path from 'path';

const pages = [
  { file: 'client/src/pages/users/Facilities.tsx', searchFields: ['name', 'location'], entity: 'Facility' },
  { file: 'client/src/pages/users/Roles.tsx', searchFields: ['name'], entity: 'Role' },
  { file: 'client/src/pages/uil/ApiDefinitions.tsx', searchFields: ['name', 'category'], entity: 'ApiDefinition' },
  { file: 'client/src/pages/uil/IntegrationProfiles.tsx', searchFields: ['facilityId', 'actionType'], entity: 'IntegrationProfile' },
  { file: 'client/src/pages/ace/Prompts.tsx', searchFields: ['name', 'language'], entity: 'Prompt' },
  { file: 'client/src/pages/ace/Tools.tsx', searchFields: ['name'], entity: 'Tool' },
  { file: 'client/src/pages/ace/Workflows.tsx', searchFields: ['name', 'code'], entity: 'Workflow' },
];

pages.forEach(({ file, searchFields, entity }) => {
  const filePath = path.join('/home/ubuntu/aicare-admin-portal', file);
  let content = fs.readFileSync(filePath, 'utf8');
  
  // Skip if already has SearchFilter
  if (content.includes('SearchFilter')) {
    console.log(`Skipping ${file} - already has SearchFilter`);
    return;
  }
  
  // Add import
  if (!content.includes('import SearchFilter')) {
    content = content.replace(
      /import EmptyState from "@\/components\/EmptyState";/,
      'import EmptyState from "@/components/EmptyState";\nimport SearchFilter from "@/components/SearchFilter";'
    );
  }
  
  // Add state variables
  content = content.replace(
    /const \[data, setData\] = useState<.*?\[\]\)>;/,
    (match) => `${match}\n  const [filteredData, setFilteredData] = useState<${entity}[]>([]);\n  const [searchTerm, setSearchTerm] = useState("");`
  );
  
  // Update loadData to set filteredData
  content = content.replace(
    /setData\(response\.data\);/,
    'setData(response.data);\n      setFilteredData(response.data);'
  );
  
  // Add filter effect
  const searchConditions = searchFields.map(field => 
    `item.${field}?.toLowerCase().includes(searchTerm.toLowerCase())`
  ).join(' ||\n          ');
  
  const filterEffect = `
  // Filter data based on search
  useEffect(() => {
    let result = [...data];

    if (searchTerm) {
      result = result.filter(
        (item) =>
          ${searchConditions}
      );
    }

    setFilteredData(result);
  }, [data, searchTerm]);

  const handleSearchChange = (value: string) => {
    setSearchTerm(value);
  };
`;
  
  content = content.replace(
    /const handleCreate = \(\) => {/,
    filterEffect + '\n  const handleCreate = () => {'
  );
  
  // Replace data.length with filteredData.length
  content = content.replace(/data\.length === 0/g, 'filteredData.length === 0');
  
  // Replace data.map with filteredData.map
  content = content.replace(/\{data\.map\(/g, '{filteredData.map(');
  
  // Add SearchFilter component before the table/empty state
  const searchPlaceholder = `Search by ${searchFields.join(', ')}...`;
  const searchComponent = `          <div className="mb-6">
            <SearchFilter
              searchPlaceholder="${searchPlaceholder}"
              onSearchChange={handleSearchChange}
            />
          </div>
`;
  
  content = content.replace(
    /(<CardContent>\s*)\{loading \?/,
    `$1${searchComponent}          {loading ?`
  );
  
  fs.writeFileSync(filePath, content, 'utf8');
  console.log(`✅ Added search to ${file}`);
});

console.log('\n✅ Search/filtering added to all pages!');
