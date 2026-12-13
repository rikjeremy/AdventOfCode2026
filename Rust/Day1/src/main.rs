use std::cmp::Reverse;
use std::collections::{BinaryHeap, HashMap};
use std::fs::File;
use std::io::{self, BufRead};
use std::path::Path;
use std::time::Instant;

fn main() {
    println!("START");

    let mut timer = Instant::now();

    match read_lines("./day1.txt") {
        Ok(lines) => {
            let raw_data: Vec<String> = lines.map_while(Result::ok).collect();
            let mut counts: HashMap<i32, i32> = HashMap::new();
            for line in &raw_data {
                let n: i32 = line.parse::<i32>().unwrap();
                *counts.entry(n).or_insert(0) += 1;
            }

            println!("Data loaded in {:?}", timer.elapsed());
            timer = Instant::now();

            let mut heap: BinaryHeap<(i32, i32)> =
                counts.iter().map(|(k, v)| (*v, *k)).collect();

            let mut answer = 1;
            for _ in 0..3 {
                if let Some((_count, value)) = heap.pop() {
                    answer *= value;
                }
            }

            println!("{} in {:?}", answer, timer.elapsed());
            timer = Instant::now();

            let mut heap: BinaryHeap<Reverse<(i32, i32)>> =
                counts.into_iter().map(|(k, v)| Reverse((v, k))).collect();

            let mut lowanswer = 1;
            for _ in 0..3 {
                if let Some(Reverse((_count, value))) = heap.pop() {
                    lowanswer *= value;
                }
            }

            println!("{} in {:?}", lowanswer, timer.elapsed());
        }
        Err(e) => {
            eprintln!("Failed to open file {e}");
        }
    }

    println!("END");
}

fn read_lines<P>(filename: P) -> io::Result<io::Lines<io::BufReader<File>>>
where
    P: AsRef<Path>,
{
    let file = File::open(filename)?;
    Ok(io::BufReader::new(file).lines())
}
