using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exerecise.PartC
{
    public class LinkedList
    {
        Node head;
        Node last;
        int count;
        Node max, min;

        /*עדכון MAX וMIN לאחר הסרת איבר חדש*/
        public void UpdateMinMaxAfterRemove(Node node)
        {
            Node current = head;
            if (node == max)
            {
                max = head;
                current = current.Next;
                while (current != null)
                {
                    if (current.Value > max.Value)
                        max = current;
                    current = current.Next;
                }
            }
            if (node == min)
            {
                current = head;
                min = head;
                current = current.Next;
                while (current != null)
                {
                    if (current.Value < min.Value)
                        min = current;
                    current = current.Next;
                }
            }
        }
        /*עדכון MAX וMIN לאחר הוספת איבר חדש*/
        public void UpdateMinMaxAfterAdd(Node node)
        {
            if (min == null || max == null)
                min = max = node;
            if (min.Value > node.Value)
                min = node;
            if (max.Value < node.Value)
                max = node;
        }
        /*  להוסיף לתחילת הרשימה*/
        public void Prepend(int num)
        {
            head = new Node(num, head);
            UpdateMinMaxAfterAdd(head);
            if (last == null)
                last = head;
            count++;
        }
        /*להוריד מסוף הרשימה*/
        public int Pop()
        {
            if (head == null)
                throw new Exception("the list is empty");
            Node node;
            if (head == last)
            {
                node = head;
                head = last = min = max = null;
            }
            else
            {
                Node current = head;
                while (current.Next != last)
                    current = current.Next;
                node = last;
                current.Next = null;
                last = current;
            }
            count--;
            UpdateMinMaxAfterRemove(node);
            return node.Value;
        }
        /*להוסיף לסוף הרשימה*/
        public void Append(int num)
        {
            Node newNode = new Node(num, null);
            UpdateMinMaxAfterAdd(newNode);
            if (head != null)
                last.Next = newNode;
            else
                head = newNode;
            last = newNode;
            count++;
        }
        /*להוריד מתחילת הרשימה*/
        public int Unqueue()
        {
            if (head == null)
                throw new Exception("the list is empty");
            Node node = head;
            if (head == last)
                head = last = null;
            else
                head = head.Next;
            count--;
            UpdateMinMaxAfterRemove(node);
            return node.Value;
        }

        public IEnumerable<int> ToList()
        {
            Node current = head;
            while (current != null)
            {
                yield return current.Value;
                current = current.Next;
            }
        }
        public IEnumerable<Node> ToListNode()
        {
            Node current = head;
            while (current != null)
            {
                yield return current;
                current = current.Next;
            }
        }
        public bool IsCircular()
        {
            int index = count;
            Node current = head;
            while (index > 0 && current != null)
            {
                current = current.Next;
                index--;
            }
            if (current != null)
                return true;
            return false;
        }
        public void Sort()
        {

            List<Node> list = ToListNode().OrderBy(x => x.Value).ToList();
            if (list.Count() == 0)
                return;
            head = list.First();
            Node temp = list.First();

            for (int i = 1; i < list.Count; i++)
            {
                temp.Next = list[i];
                temp = temp.Next;
            }
            temp.Next = null;
            last = temp;
        }

        public Node GetMaxNode()
        {
            return max;
        }
        public Node GetMinNode()
        {
            return min;
        }
    }
}
