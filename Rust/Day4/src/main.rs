use std::fs::File;
use std::io::{self, BufRead};
use std::path::Path;
use std::time::Instant;

fn main() {
    println!("START");

    let mut timer = Instant::now();

    match read_lines("./day4.txt") {
        Ok(lines) => {
            let raw_data: Vec<String> = lines.map_while(Result::ok).collect();
            
            println!("Data loaded in {:?}", timer.elapsed());
            timer = Instant::now();

            let mut instructions = 0;
            for b in &raw_data {
                instructions += get_instruction_count(b)
            }

            let answer1 = instructions;

            println!("{} in {:?}", answer1, timer.elapsed());
            timer = Instant::now();

            let barcode = raw_data.concat();

            let answer2 = get_instruction_count(&barcode);

            println!("{} in {:?}", answer2, timer.elapsed());
        }
        Err(e) => {
            eprintln!("Failed to open file {e}");
        }
    }

    println!("END");
}

fn get_instruction_count(barcode: &str) -> i32 {

            let bytes = barcode.as_bytes();

            let mut seen_chars = [false; 256];
            let mut unique_count = 0;
            let mut fixed = Vec::with_capacity(bytes.len());
            
            for (idx, &b) in bytes.iter().enumerate() {
                if b != b'?' {
                    if !seen_chars[b as usize] {
                        seen_chars[b as usize] = true;
                        unique_count += 1;
                    }
                    fixed.push((idx, b));
                }
            }
            
            // we can shortcut if there is only 1 fixed character or there are no fixed characters
            if unique_count < 2
            {
                return 1;
            }

             let mut owner_at_mod = vec![0u8; bytes.len()+1];

            // otherwise we need to find the shortest length where each unique character have moduli that no _different_ character has.
            'outer: for i in unique_count..=barcode.chars().count() {
                owner_at_mod[..i].fill(0);

                for &(idx, b) in &fixed {
                    let rem = idx % i;
                    let existing = owner_at_mod[rem];
                

                    if existing == 0 {
                        owner_at_mod[rem] = b;
                    } else if existing != b {
                        continue 'outer;
                    }

                }

                return i as i32;
            }
            return 0;
}



fn read_lines<P>(filename: P) -> io::Result<io::Lines<io::BufReader<File>>>
where
    P: AsRef<Path>,
{
    let file = File::open(filename)?;
    Ok(io::BufReader::new(file).lines())
}
