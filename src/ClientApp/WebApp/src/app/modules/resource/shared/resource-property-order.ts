import { ResDefinitionPropertyItemDto } from 'src/app/services/api/models/resource-mod/res-definition-property-item-dto.model';

export function sortResourceProperties(
  properties: readonly ResDefinitionPropertyItemDto[],
): ResDefinitionPropertyItemDto[] {
  return [...properties].sort((left, right) => {
    if (left.isRequired !== right.isRequired) {
      return left.isRequired ? -1 : 1;
    }

    return left.name.localeCompare(right.name, undefined, {
      numeric: true,
      sensitivity: 'base',
    });
  });
}
