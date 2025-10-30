class Program
{
    public static void Main(string[] args)
    {
        int[] nums1 = { 1, 3, 5, 0, 0, 0 };
        int[] nums2 = { 2, 4, 6 };
        Merge(nums1, 3, nums2, 3);

        Console.WriteLine(string.Join(", ", nums1));

    }

    static void Merge(int[] nums1, int m, int[] nums2, int n)
    {
        int i = m - 1;       
        int j = n - 1;       
        int k = m + n - 1;   

        while (i >= 0 && j >= 0)
        {
            if (nums1[i] > nums2[j])
            {
                nums1[k] = nums1[i];
                i--;
            }
            else
            {
                nums1[k] = nums2[j];
                j--;
            }
            k--;
        }

        
        while (j >= 0)
        {
            nums1[k] = nums2[j];
            j--;
            k--;
        }
    }

}
