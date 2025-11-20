import fs from 'fs';

const files = [
  'client/src/pages/users/Facilities.tsx',
  'client/src/pages/users/Roles.tsx',
  'client/src/pages/uil/ApiDefinitions.tsx',
  'client/src/pages/uil/IntegrationProfiles.tsx',
  'client/src/pages/ace/Prompts.tsx',
  'client/src/pages/ace/Tools.tsx',
  'client/src/pages/ace/Workflows.tsx',
];

files.forEach(file => {
  const filePath = `/home/ubuntu/aicare-admin-portal/${file}`;
  let content = fs.readFileSync(filePath, 'utf8');
  
  // Remove duplicate filter effects that were placed incorrectly
  content = content.replace(/\/\/ Filter data based on search[\s\S]*?const handleSearchChange[\s\S]*?};[\s\S]*?const handleCreate = \(\) => {/g, 
    'const handleCreate = () => {');
  
  fs.writeFileSync(filePath, content, 'utf8');
  console.log(`Fixed ${file}`);
});

console.log('Done!');
