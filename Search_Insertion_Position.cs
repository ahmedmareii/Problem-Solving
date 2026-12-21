for(int i =0;i<nums.Length;i++)
            {
                mid=(left+right)/2;
                if(target == nums[mid])
                {
                    index = i;
                    break;
                }
                else if(target > nums[mid])
                {
                    left = mid;
                }
                else if(target<nums[mid])
                {
                    right = mid;
                }
                
            }