import { useQuery } from '@tanstack/vue-query'
import { pizzaService } from '../services/pizzaService'

export function usePizzaDetail(id) {
  return useQuery({
    queryKey: ['pizza', id],
    queryFn: async () => {
      const response = await pizzaService.getPizzaById(id.value)
      return response.data
    },
    enabled: () => !!id.value, // Only run query if ID exists
    staleTime: 1000 * 60 * 5, // 5 minutes
    cacheTime: 1000 * 60 * 10 // 10 minutes
  })
}
