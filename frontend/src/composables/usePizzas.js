import { useQuery } from '@tanstack/vue-query'
import { pizzaService } from '../services/pizzaService'

export function usePizzas() {
  return useQuery({
    queryKey: ['pizzas'],
    queryFn: async () => {
      const response = await pizzaService.getAllPizzas()
      return response.data
    },
    staleTime: 1000 * 60 * 5, // 5 minutes
    cacheTime: 1000 * 60 * 10 // 10 minutes
  })
}
